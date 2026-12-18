extends SceneTree

const MAIN_SCENE := "res://expansions/zone_tuomiokirkko/scenes/TuomiokirkkoMain.tscn"
const PLAYER_OUT_OF_RANGE_POS := Vector3(-2.5, 0.0, -2.0)
const PLAYER_HANDOFF_POS := Vector3(-2.5, 0.0, -3.8)
const GUARD_POS := Vector3(3.5, 0.0, -3.8)

var _failed := false
var _tag := "suite"

var _prompt_visible := false
var _prompt_label := ""
var _prompt_world_pos := Vector3.ZERO
var _prompt_event_count := 0
var _evidence_events: Array[Dictionary] = []
var _ohrana_events: Array[Dictionary] = []
var _objective_events: Array[Dictionary] = []
var _suspicion_events: Array[Dictionary] = []
var _toast_events: Array[String] = []


func _initialize() -> void:
	call_deferred("_run")


func _check(ok: bool, check_name: String, err_code: String, detail: String) -> void:
	if ok:
		print("PASS [%s] %s | %s" % [_tag, check_name, detail])
	else:
		print("FAIL [%s] %s code=%s | %s" % [_tag, check_name, err_code, detail])
		_failed = true


func _run() -> void:
	var branch := ""
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--branch="):
			branch = arg.trim_prefix("--branch=")

	if branch.is_empty():
		_run_orchestrator()
	elif branch == "unseen" or branch == "seen":
		await _run_branch(branch)
	else:
		_tag = "args"
		_check(false, "BRANCH_ARG", "ERR_UNKNOWN_BRANCH", "Unsupported --branch value: " + branch)
		quit(1)


func _run_orchestrator() -> void:
	_tag = "suite"
	var exe := OS.get_executable_path()
	var project_path := ProjectSettings.globalize_path("res://")

	for branch in ["unseen", "seen"]:
		var output: Array = []
		var args := PackedStringArray([
			"--headless",
			"--fixed-fps", "60",
			"--path", project_path,
			"--script", "res://tools/visual_review/handoff_m0.gd",
			"--",
			"--branch=" + branch
		])
		var exit_code := OS.execute(exe, args, output, true)
		var joined := ""
		for line in output:
			joined += str(line)
		print(joined.strip_edges(false, true))

		var has_complete := joined.contains("PASS [%s] branch complete" % branch)
		var has_fail_line := false
		for raw_line in joined.split("\n"):
			if raw_line.strip_edges().begins_with("FAIL "):
				has_fail_line = true
				break

		var proc_ok := exit_code == 0 and has_complete and not has_fail_line
		_check(
			proc_ok,
			"CHILD_PROCESS_" + branch.to_upper(),
			"ERR_CHILD_PROCESS_" + branch.to_upper(),
			"%s process exit=%d complete=%s fail_lines=%s" % [branch, exit_code, str(has_complete), str(has_fail_line)]
		)

	if _failed:
		print("FAIL [suite] SUITE_RESULT code=ERR_SUITE_FAILED | one or more handoff branches failed")
		quit(1)
	else:
		print("PASS [suite] all handoff branches verified")
		quit(0)


func _send_key_e(pressed: bool) -> void:
	var ev := InputEventKey.new()
	ev.keycode = KEY_E
	ev.physical_keycode = KEY_E
	ev.pressed = pressed
	ev.echo = false
	Input.parse_input_event(ev)
	Input.flush_buffered_events()


func _press_and_release_e() -> void:
	_send_key_e(true)
	await process_frame
	_send_key_e(false)
	await process_frame


func _wait_physics_frames(count: int) -> void:
	for _i in count:
		await physics_frame


func _wait_process_frames(count: int) -> void:
	for _i in count:
		await process_frame


func _on_prompt_changed(visible_flag: bool, label: String, world_pos: Vector3) -> void:
	_prompt_visible = visible_flag
	_prompt_label = label
	_prompt_world_pos = world_pos
	_prompt_event_count += 1


func _on_evidence_created(evidence_id: String, evidence_type: String, location: Vector3) -> void:
	_evidence_events.append({
		"id": evidence_id,
		"type": evidence_type,
		"location": location
	})


func _on_ohrana_updated(dossier_heat: float, linked_to_civilian: bool) -> void:
	_ohrana_events.append({
		"heat": dossier_heat,
		"linked": linked_to_civilian
	})


func _on_objective_updated(objective_title: String, cover_title: String) -> void:
	_objective_events.append({
		"objective": objective_title,
		"cover": cover_title
	})


func _on_suspicion_changed(current_suspicion: float, max_suspicion: float) -> void:
	_suspicion_events.append({
		"current": current_suspicion,
		"max": max_suspicion
	})


func _on_toast(message: String) -> void:
	_toast_events.append(message)


func _run_branch(branch: String) -> void:
	_tag = branch
	var expect_seen := branch == "seen"

	var load_err := change_scene_to_file(MAIN_SCENE)
	_check(load_err == OK, "LOAD_MAIN_SCENE", "ERR_LOAD_MAIN_SCENE", "loaded main scene err=%d" % load_err)
	if load_err != OK:
		quit(1)
		return
	await scene_changed

	var world := root.get_node_or_null("WorldState")
	var bus := root.get_node_or_null("EventBus")
	var player := current_scene.get_node_or_null("Player") as CharacterBody3D
	var guard := current_scene.get_node_or_null("TuomiokirkkoBlockBuilder/GendarmePatrol") as CharacterBody3D
	var sensor := guard.get_node_or_null("SuspicionSensor") as Node3D if guard != null else null
	var contact := current_scene.get_node_or_null("TuomiokirkkoBlockBuilder/MarketStallInteractable/PressContactNpc") as Node3D
	var cart := current_scene.get_node_or_null("TuomiokirkkoBlockBuilder/HorseCartAmbient")

	var nodes_ok := world != null and bus != null and player != null and guard != null and sensor != null and contact != null
	_check(nodes_ok, "SCENE_NODES", "ERR_MISSING_SCENE_NODES", "WorldState, EventBus, Player, GendarmePatrol, SuspicionSensor, PressContactNpc found")
	if not nodes_ok:
		quit(1)
		return

	_check(
		get_first_node_in_group("player") == player and get_first_node_in_group("guard") == guard,
		"SCENE_GROUPS",
		"ERR_GROUP_MISMATCH",
		"player and guard groups match main scene instances"
	)

	# Freeze automatic patrol, player input movement/decay, and ambient cart so positioning is deterministic.
	guard.set_physics_process(false)
	guard.velocity = Vector3.ZERO
	player.set_physics_process(false)
	player.velocity = Vector3.ZERO
	if cart != null:
		cart.set_physics_process(false)

	var signal_names := [
		"InteractPromptChanged",
		"EvidenceCreated",
		"OhranaDossierUpdated",
		"ObjectiveUpdated",
		"SuspicionChanged",
		"ToastNotification"
	]
	var has_all_signals := true
	for sig_name in signal_names:
		if not bus.has_signal(sig_name):
			has_all_signals = false
	_check(has_all_signals, "EVENTBUS_SIGNALS", "ERR_EVENTBUS_SIGNALS_MISSING", "EventBus exposes required handoff signals")
	if not has_all_signals:
		quit(1)
		return

	var cb_prompt := Callable(self, "_on_prompt_changed")
	var cb_evidence := Callable(self, "_on_evidence_created")
	var cb_ohrana := Callable(self, "_on_ohrana_updated")
	var cb_objective := Callable(self, "_on_objective_updated")
	var cb_suspicion := Callable(self, "_on_suspicion_changed")
	var cb_toast := Callable(self, "_on_toast")

	bus.connect("InteractPromptChanged", cb_prompt)
	bus.connect("EvidenceCreated", cb_evidence)
	bus.connect("OhranaDossierUpdated", cb_ohrana)
	bus.connect("ObjectiveUpdated", cb_objective)
	bus.connect("SuspicionChanged", cb_suspicion)
	bus.connect("ToastNotification", cb_toast)

	# Verify clean initial state.
	_check(
		world.ProofDelivered == false
		and world.ActiveObjective == "TOIMITA OIKOVEDOS"
		and is_equal_approx(world.StreetSuspicion, 0.0)
		and is_equal_approx(world.OhranaDossierHeat, 12.0),
		"INITIAL_STATE",
		"ERR_DIRTY_INITIAL_STATE",
		"initial ProofDelivered=false objective=TOIMITA OIKOVEDOS suspicion=0 heat=12"
	)

	# Phase A: Test E outside InteractRadius (3.4 m).
	player.global_position = PLAYER_OUT_OF_RANGE_POS
	guard.global_position = GUARD_POS
	guard.look_at(guard.global_position + Vector3.RIGHT, Vector3.UP)
	await _wait_physics_frames(3)
	await _wait_process_frames(2)

	var out_dist := contact.global_position.distance_to(player.global_position)
	_check(
		out_dist > float(contact.InteractRadius) and not _prompt_visible,
		"PROMPT_OUT_OF_RANGE",
		"ERR_PROMPT_OUT_OF_RANGE",
		"out of range dist=%.2f > %.2f and prompt hidden" % [out_dist, float(contact.InteractRadius)]
	)

	await _press_and_release_e()
	await _wait_physics_frames(1)

	_check(
		world.ProofDelivered == false
		and world.ActiveObjective == "TOIMITA OIKOVEDOS"
		and is_equal_approx(world.StreetSuspicion, 0.0)
		and is_equal_approx(world.OhranaDossierHeat, 12.0)
		and _evidence_events.is_empty()
		and _ohrana_events.is_empty()
		and _objective_events.is_empty()
		and _suspicion_events.is_empty()
		and _toast_events.is_empty(),
		"OUT_OF_RANGE_E_NOOP",
		"ERR_OUT_OF_RANGE_E_MUTATED_STATE",
		"pressing E outside InteractRadius did not trigger delivery or events"
	)

	# Phase B: Move player near contact in an unobstructed plaza spot and orient guard.
	player.global_position = PLAYER_HANDOFF_POS
	guard.global_position = GUARD_POS
	if expect_seen:
		guard.look_at(player.global_position, Vector3.UP)
	else:
		guard.look_at(guard.global_position + Vector3.RIGHT, Vector3.UP)

	await _wait_physics_frames(3)
	for _i in 10:
		await process_frame
		if _prompt_visible:
			break

	var handoff_dist := contact.global_position.distance_to(player.global_position)
	var expected_prompt_pos := contact.global_position + Vector3.UP * 1.45
	_check(
		handoff_dist <= float(contact.InteractRadius)
		and _prompt_visible
		and _prompt_label == "[E] LUOVUTA OIKOVEDOS"
		and _prompt_world_pos.distance_to(expected_prompt_pos) < 0.01,
		"PROMPT_SHOWN_IN_RANGE",
		"ERR_PROMPT_NOT_SHOWN",
		"in range dist=%.2f <= %.2f prompt_visible=%s label=%s" % [handoff_dist, float(contact.InteractRadius), str(_prompt_visible), _prompt_label]
	)

	# Confirm real 3D physics world line of sight is unobstructed from guard eye to player torso.
	var eye_origin := guard.global_position + Vector3.UP * 1.65
	var target_point := player.global_position + Vector3.UP * 1.25
	var ray_query := PhysicsRayQueryParameters3D.create(eye_origin, target_point)
	ray_query.exclude = [guard.get_rid()]
	var ray_hit := guard.get_world_3d().direct_space_state.intersect_ray(ray_query)
	_check(
		not ray_hit.is_empty() and ray_hit.get("collider") == player,
		"PHYSICS_LOS_UNOBSTRUCTED",
		"ERR_PHYSICS_LOS_BLOCKED",
		"physics raycast from guard eye to player hits Player directly"
	)

	var sensor_seen: bool = sensor.CanSeePlayer(player)
	var guard_seen: bool = guard.IsSeeingPlayer(player)
	_check(
		sensor_seen == expect_seen and guard_seen == expect_seen,
		"SENSOR_SIGHTING",
		"ERR_SENSOR_SIGHT_MISMATCH",
		"sensor=%s guard=%s expected=%s" % [str(sensor_seen), str(guard_seen), str(expect_seen)]
	)

	# Phase C: Dispatch E press through real input pipeline and measure immediately before any physics decay.
	var pre_suspicion := float(world.StreetSuspicion)
	var pre_heat := float(world.OhranaDossierHeat)

	_send_key_e(true)

	var imm_delivered := bool(world.ProofDelivered)
	var imm_objective := str(world.ActiveObjective)
	var imm_suspicion := float(world.StreetSuspicion)
	var imm_heat := float(world.OhranaDossierHeat)
	var imm_prompt_visible := _prompt_visible
	var imm_evidence_count := _evidence_events.size()

	await process_frame
	_send_key_e(false)
	await process_frame

	_check(
		imm_delivered and bool(world.ProofDelivered),
		"PROOF_DELIVERED",
		"ERR_PROOF_NOT_DELIVERED",
		"immediate ProofDelivered=%s final=%s" % [str(imm_delivered), str(world.ProofDelivered)]
	)
	_check(
		not imm_prompt_visible and not _prompt_visible and _prompt_world_pos == Vector3.ZERO,
		"PROMPT_CLEARED",
		"ERR_PROMPT_NOT_CLEARED",
		"prompt cleared immediately=%s post_release=%s" % [str(not imm_prompt_visible), str(not _prompt_visible)]
	)

	if expect_seen:
		_check(
			imm_objective == "PAKENE TUOMIOKIRKKOSILLAN YLI"
			and _objective_events.size() == 1
			and _objective_events[0]["objective"] == "PAKENE TUOMIOKIRKKOSILLAN YLI"
			and _objective_events[0]["cover"] == str(world.ActiveCoverRole),
			"SEEN_OBJECTIVE",
			"ERR_SEEN_OBJECTIVE_MISMATCH",
			"objective=%s events=%d" % [imm_objective, _objective_events.size()]
		)
		_check(
			is_equal_approx(imm_suspicion - pre_suspicion, 320.0)
			and is_equal_approx(imm_suspicion, 320.0)
			and _suspicion_events.size() == 1
			and is_equal_approx(float(_suspicion_events[0]["current"]), 320.0),
			"SEEN_SUSPICION",
			"ERR_SEEN_SUSPICION_MISMATCH",
			"immediate suspicion=%.1f delta=%.1f events=%d" % [imm_suspicion, imm_suspicion - pre_suspicion, _suspicion_events.size()]
		)
		_check(
			is_equal_approx(imm_heat - pre_heat, 25.0)
			and is_equal_approx(imm_heat, 37.0)
			and _ohrana_events.size() == 1
			and is_equal_approx(float(_ohrana_events[0]["heat"]), 37.0)
			and bool(_ohrana_events[0]["linked"]) == true,
			"SEEN_OHRANA",
			"ERR_SEEN_OHRANA_MISMATCH",
			"immediate heat=%.1f delta=%.1f events=%d linked=%s" % [
				imm_heat,
				imm_heat - pre_heat,
				_ohrana_events.size(),
				str(_ohrana_events[0]["linked"]) if _ohrana_events.size() > 0 else "none"
			]
		)
		_check(
			imm_evidence_count == 1
			and _evidence_events.size() == 1
			and _evidence_events[0]["id"] == "ev_tuomiokirkko_handoff"
			and _evidence_events[0]["type"] == "witnessed_handoff"
			and (_evidence_events[0]["location"] as Vector3).distance_to(contact.global_position) < 0.01,
			"SEEN_EVIDENCE",
			"ERR_SEEN_EVIDENCE_MISMATCH",
			"evidence count=%d id=%s type=%s loc=%s" % [
				imm_evidence_count,
				str(_evidence_events[0]["id"]) if _evidence_events.size() > 0 else "none",
				str(_evidence_events[0]["type"]) if _evidence_events.size() > 0 else "none",
				str(_evidence_events[0]["location"]) if _evidence_events.size() > 0 else "none"
			]
		)
	else:
		_check(
			imm_objective == "PALAA AURAJOEN RANTAAN"
			and _objective_events.size() == 1
			and _objective_events[0]["objective"] == "PALAA AURAJOEN RANTAAN"
			and _objective_events[0]["cover"] == str(world.ActiveCoverRole),
			"UNSEEN_OBJECTIVE",
			"ERR_UNSEEN_OBJECTIVE_MISMATCH",
			"objective=%s events=%d" % [imm_objective, _objective_events.size()]
		)
		_check(
			is_equal_approx(imm_suspicion - pre_suspicion, 0.0)
			and is_equal_approx(imm_suspicion, 0.0)
			and _suspicion_events.is_empty(),
			"UNSEEN_SUSPICION",
			"ERR_UNSEEN_SUSPICION_MISMATCH",
			"immediate suspicion=%.1f delta=%.1f events=%d" % [imm_suspicion, imm_suspicion - pre_suspicion, _suspicion_events.size()]
		)
		_check(
			is_equal_approx(imm_heat - pre_heat, 0.0)
			and is_equal_approx(imm_heat, 12.0)
			and _ohrana_events.is_empty(),
			"UNSEEN_OHRANA",
			"ERR_UNSEEN_OHRANA_MISMATCH",
			"immediate heat=%.1f delta=%.1f events=%d" % [imm_heat, imm_heat - pre_heat, _ohrana_events.size()]
		)
		_check(
			imm_evidence_count == 0 and _evidence_events.is_empty(),
			"UNSEEN_EVIDENCE",
			"ERR_UNSEEN_EVIDENCE_MISMATCH",
			"evidence count=%d" % imm_evidence_count
		)

	_check(
		_toast_events.size() == 1,
		"TOAST_EMITTED_ONCE",
		"ERR_TOAST_COUNT_MISMATCH",
		"toast count=%d" % _toast_events.size()
	)

	# Phase D: Verify second E press does nothing after ContactNpc._Process settles.
	var snap_delivered := bool(world.ProofDelivered)
	var snap_objective := str(world.ActiveObjective)
	var snap_suspicion := float(world.StreetSuspicion)
	var snap_heat := float(world.OhranaDossierHeat)
	var snap_evidence_count := _evidence_events.size()
	var snap_ohrana_count := _ohrana_events.size()
	var snap_objective_count := _objective_events.size()
	var snap_suspicion_count := _suspicion_events.size()
	var snap_toast_count := _toast_events.size()
	var snap_prompt_count := _prompt_event_count

	await _press_and_release_e()
	await _wait_physics_frames(2)
	await _wait_process_frames(2)

	var second_e_noop := (
		bool(world.ProofDelivered) == snap_delivered
		and str(world.ActiveObjective) == snap_objective
		and is_equal_approx(float(world.StreetSuspicion), snap_suspicion)
		and is_equal_approx(float(world.OhranaDossierHeat), snap_heat)
		and _evidence_events.size() == snap_evidence_count
		and _ohrana_events.size() == snap_ohrana_count
		and _objective_events.size() == snap_objective_count
		and _suspicion_events.size() == snap_suspicion_count
		and _toast_events.size() == snap_toast_count
		and _prompt_event_count == snap_prompt_count
		and not _prompt_visible
	)
	_check(
		second_e_noop,
		"SECOND_E_NOOP",
		"ERR_SECOND_E_MUTATED_STATE",
		"second E press/release caused zero state or event changes"
	)

	# Phase E: Clean signal disconnect and scene teardown.
	bus.disconnect("InteractPromptChanged", cb_prompt)
	bus.disconnect("EvidenceCreated", cb_evidence)
	bus.disconnect("OhranaDossierUpdated", cb_ohrana)
	bus.disconnect("ObjectiveUpdated", cb_objective)
	bus.disconnect("SuspicionChanged", cb_suspicion)
	bus.disconnect("ToastNotification", cb_toast)

	for speaker in current_scene.find_children("*", "AudioStreamPlayer3D", true, false):
		speaker.stop()
	await create_timer(0.2).timeout
	OS.delay_msec(150)
	unload_current_scene()
	await _wait_process_frames(12)

	if _failed:
		print("FAIL [%s] BRANCH_RESULT code=ERR_BRANCH_FAILED | branch failed" % branch)
		quit(1)
	else:
		print("PASS [%s] branch complete" % branch)
		quit(0)
