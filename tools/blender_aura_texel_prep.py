"""
Projekti Aura — Blender 4.x Asset & Skarven Texel-Density Prep Script
Käyttö Blenderissä: Scripting -> Open -> Run Script (valitse ensin 3D-objekti).
1. Tarkistaa kolmiomäärän budjetin
2. Poistaa normal-kartat materiaaleista (Skarven-sääntö) ja asettaa Closest-suodatuksen
3. Vie puhtaan .glb-tiedoston Godot 4.8:aan (+Y ylös, 1 yksikkö = 1 m)
"""

import bpy
import bmesh
import os

TARGET_TEXELS_PER_METER = 48.0  # 48 px/m rakennukset, 64 px/m hahmot/rekvisiitta
MAX_TRIANGLES_PROP = 3500
EXPORT_DIR = bpy.path.abspath("//exports_glb")


def prep_selected_object(obj, target_tpm=TARGET_TEXELS_PER_METER):
    if obj.type != 'MESH':
        print(f"[AuraPrep] Ohitetaan ei-mesh: {obj.name}")
        return

    bpy.context.view_layer.objects.active = obj
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)

    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bmesh.ops.triangulate(bm, faces=bm.faces[:])
    tri_count = len(bm.faces)
    bm.free()

    if tri_count > MAX_TRIANGLES_PROP:
        print(f"[AuraPrep] VAROITUS: {obj.name} sisältää {tri_count} kolmiota (suositus <= {MAX_TRIANGLES_PROP}).")
    else:
        print(f"[AuraPrep] OK: {obj.name} ({tri_count} kolmiota).")

    for slot in obj.material_slots:
        mat = slot.material
        if not mat or not mat.use_nodes:
            continue
        nodes = mat.node_tree.nodes
        for node in list(nodes):
            if node.type == 'NORMAL_MAP':
                nodes.remove(node)
                print(f"[AuraPrep] Poistettu Normal Map materiaalista: {mat.name}")
            elif node.type == 'TEX_IMAGE':
                node.interpolation = 'Closest'


def export_selected_glb(filename="asset_aura.glb"):
    os.makedirs(EXPORT_DIR, exist_ok=True)
    out_path = os.path.join(EXPORT_DIR, filename)
    bpy.ops.export_scene.gltf(
        filepath=out_path,
        export_format='GLB',
        use_selection=True,
        export_yup=True,
        export_apply=True
    )
    print(f"[AuraPrep] Viety Godotiin: {out_path}")


if __name__ == "__main__":
    selected = bpy.context.selected_objects
    if not selected:
        print("[AuraPrep] Valitse vähintään yksi mesh-objekti.")
    else:
        for o in selected:
            prep_selected_object(o)
        export_selected_glb(f"{selected[0].name}.glb")
