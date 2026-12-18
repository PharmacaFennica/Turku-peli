#!/usr/bin/env python3
"""Offline GIS preprocessing and verification tool for Projekti Aura (P5.5).

Fetches official open geospatial data from the City of Turku WFS (EPSG:3067,
N2000 vertical datum, CC BY 4.0) and independent OpenStreetMap/Nominatim control
points (ODbL), computes verified double-precision coordinates relative to the
Auransilta bridge origin, builds a sparse 150 m x 150 m chunk registry with a
seamless 10 m N2000 elevation grid, and emits deterministic JSON files under
expansions/zone_tuomiokirkko/geodata/.

Use --verify-only to validate existing JSON outputs offline without network calls.
"""

from __future__ import annotations

import argparse
import datetime
import hashlib
import json
import math
import pathlib
import re
import struct
import sys
import time
import urllib.parse
import urllib.request
import xml.etree.ElementTree as ET
from typing import Any

WFS_URL = "https://turku.asiointi.fi/TeklaOGCWeb/WFS.ashx"
NOMINATIM_URL = "https://nominatim.openstreetmap.org/search"
USER_AGENT = "ProjektAura-P55-Geodata/1.0"

CHUNK_SIZE_M = 150.0
GRID_STEP_M = 10.0
GRID_SAMPLES_PER_AXIS = int(round(CHUNK_SIZE_M / GRID_STEP_M)) + 1  # 16
HISTORICAL_CUTOFF_YEAR = 1911

MERCATOR_MAP_RES_PATH = "res://expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914.jpg"
MERCATOR_JGW_RES_PATH = "res://expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914.jgw"
MERCATOR_PRJ_RES_PATH = "res://expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914.prj"
MERCATOR_GEOREF_RES_PATH = "res://expansions/zone_tuomiokirkko/geodata/maps/turku_mercator_1913_1914_georef.json"
MERCATOR_EXPECTED_SHA256 = "5c09aaecefb83f971b77b861a963a654d8deb264483455635d584396c1378fb6"
MERCATOR_SCALE_BAR_ESTIMATE_M_PER_PX = 2.609

EPSG_3067_WKT = (
    'PROJCS["ETRS89 / TM35FIN(E,N)",'
    'GEOGCS["ETRS89",'
    'DATUM["European_Terrestrial_Reference_System_1989",'
    'SPHEROID["GRS 1980",6378137,298.257222101]],'
    'PRIMEM["Greenwich",0],'
    'UNIT["degree",0.0174532925199433]],'
    'PROJECTION["Transverse_Mercator"],'
    'PARAMETER["latitude_of_origin",0],'
    'PARAMETER["central_meridian",27],'
    'PARAMETER["scale_factor",0.9996],'
    'PARAMETER["false_easting",500000],'
    'PARAMETER["false_northing",0],'
    'UNIT["metre",1],'
    'AUTHORITY["EPSG","3067"]]'
)

# 10 verified Turku WFS (EPSG:3067) Ground Control Points paired with 0-based pixel centers
# on Turku_asemakaava_1914_(2).jpg (Mercator 1913-1914, 2000 x 1146 px).
MERCATOR_1914_GCPS: list[dict[str, Any]] = [
    {
        "id": "auransilta",
        "name": "Auransilta (1907)",
        "legend_number": "",
        "source_id": "turku_wfs_katualueet:94156130,94156066,94155143",
        "epsg3067": [239889.012, 6710714.999],
        "pixel_xy": [1315.5, 661.5],
    },
    {
        "id": "tuomiokirkkosilta",
        "name": "Tuomiokirkkosilta (1904)",
        "legend_number": "",
        "source_id": "turku_wfs_katualueet",
        "epsg3067": [240205.159, 6711100.977],
        "pixel_xy": [1494.5, 592.5],
    },
    {
        "id": "turun_kauppatori",
        "name": "Turun kauppatori (Aleksanterintori)",
        "legend_number": "",
        "source_id": "turku_wfs_katualueet",
        "epsg3067": [239759.591, 6711070.630],
        "pixel_xy": [1337.5, 518.0],
    },
    {
        "id": "turun_kaupungintalo",
        "name": "Turun kaupungintalo (1811)",
        "legend_number": "35",
        "source_id": "turku_wfs_rakennukset:1032958849",
        "epsg3067": [239828.938, 6710746.835],
        "pixel_xy": [1300.0, 638.0],
    },
    {
        "id": "turun_tuomiokirkko",
        "name": "Turun tuomiokirkko (1300)",
        "legend_number": "48 (sv) / 46 (fi)",
        "source_id": "turku_wfs_rakennukset:103371570S",
        "epsg3067": [240395.502, 6711111.641],
        "pixel_xy": [1562.0, 627.0],
    },
    {
        "id": "vanha_akatemiatalo",
        "name": "Vanha Akatemiatalo (1816)",
        "legend_number": "49",
        "source_id": "turku_wfs_rakennukset:103371569R",
        "epsg3067": [240457.000, 6711034.613],
        "pixel_xy": [1565.5, 665.5],
    },
    {
        "id": "vartiovuori",
        "name": "Vartiovuoren tähtitorni (1819)",
        "legend_number": "59",
        "source_id": "turku_wfs_rakennukset:103446958M",
        "epsg3067": [240270.003, 6710711.089],
        "pixel_xy": [1441.5, 737.5],
    },
    {
        "id": "taidemuseo",
        "name": "Turun taidemuseo (1904)",
        "legend_number": "3",
        "source_id": "turku_wfs_rakennukset:103321634X",
        "epsg3067": [239497.648, 6711361.077],
        "pixel_xy": [1308.0, 368.0],
    },
    {
        "id": "mikaelinkirkko",
        "name": "Mikaelinkirkko (1905)",
        "legend_number": "6",
        "source_id": "turku_wfs_rakennukset:103371568P",
        "epsg3067": [238692.860, 6710819.720],
        "pixel_xy": [937.0, 395.0],
    },
    {
        "id": "turun_linna",
        "name": "Turun linna (1280)",
        "legend_number": "45",
        "source_id": "turku_wfs_rakennukset:103371526B",
        "epsg3067": [237533.357, 6709408.971],
        "pixel_xy": [280.0, 645.5],
    },
]

# Corridor chunks: X in [-1, 3] (E0 - 150 .. E0 + 600), Z in [-3, 0] (N0 - 150 .. N0 + 450)
CHUNK_X_RANGE = range(-1, 4)
CHUNK_Z_RANGE = range(-3, 1)

NS = {
    "gml": "http://www.opengis.net/gml",
    "GIS": "http://www.tekla.com/schemas/GIS",
}


def repo_root() -> pathlib.Path:
    return pathlib.Path(__file__).resolve().parents[2]


def geodata_dir(root: pathlib.Path) -> pathlib.Path:
    return root / "expansions" / "zone_tuomiokirkko" / "geodata"


def wfs_bbox(typename: str, e1: float, n1: float, e2: float, n2: float, max_features: int = 2000) -> str:
    flt = (
        '<Filter xmlns="http://www.opengis.net/ogc" xmlns:gml="http://www.opengis.net/gml">'
        "<BBOX><PropertyName>Geometry</PropertyName>"
        f'<gml:Envelope srsName="EPSG:3067"><gml:lowerCorner>{e1:.3f} {n1:.3f}</gml:lowerCorner>'
        f'<gml:upperCorner>{e2:.3f} {n2:.3f}</gml:upperCorner></gml:Envelope></BBOX></Filter>'
    )
    params = {
        "service": "WFS",
        "version": "1.1.0",
        "request": "GetFeature",
        "typeName": typename,
        "srsName": "EPSG:3067",
        "maxFeatures": str(max_features),
        "filter": flt,
    }
    url = f"{WFS_URL}?{urllib.parse.urlencode(params)}"
    req = urllib.request.Request(url, headers={"User-Agent": USER_AGENT})
    with urllib.request.urlopen(req, timeout=30) as resp:
        return resp.read().decode("utf-8", errors="replace")


def tiled_wfs_query(
    typename: str,
    e_min: float,
    n_min: float,
    e_max: float,
    n_max: float,
    tile_m: float = 250.0,
) -> list[ET.Element]:
    """Query WFS in 250x250 m tiles and deduplicate by gml:id to avoid server truncation."""
    by_gml_id: dict[str, ET.Element] = {}
    tag = f"{{{NS['GIS']}}}{typename.split(':', 1)[1]}"
    e = e_min
    while e < e_max - 1e-6:
        e2 = min(e + tile_m, e_max)
        n = n_min
        while n < n_max - 1e-6:
            n2 = min(n + tile_m, n_max)
            xml_text = wfs_bbox(typename, e, n, e2, n2, max_features=2000)
            root = ET.fromstring(xml_text)
            elems = root.findall(f".//{tag}")
            if len(elems) >= 2000:
                raise RuntimeError(
                    f"WFS tile hit maxFeatures=2000 for {typename} [{e},{n},{e2},{n2}]; shrink tile_m."
                )
            for fm in elems:
                gid = fm.attrib.get(f"{{{NS['gml']}}}id") or fm.attrib.get("gml:id") or ""
                if gid and gid not in by_gml_id:
                    by_gml_id[gid] = fm
            n = n2
        e = e2
    return list(by_gml_id.values())


def parse_pos_pairs(text: str) -> list[tuple[float, float]]:
    vals = [float(x) for x in text.split()]
    return [(vals[i], vals[i + 1]) for i in range(0, len(vals) - 1, 2)]


def parse_exterior_rings(elem: ET.Element) -> list[list[tuple[float, float]]]:
    rings: list[list[tuple[float, float]]] = []
    for ext in elem.findall(".//gml:exterior//gml:posList", NS):
        if ext.text:
            pts = parse_pos_pairs(ext.text)
            if len(pts) >= 3:
                rings.append(pts)
    if not rings:
        for pl in elem.findall(".//gml:posList", NS):
            if pl.text:
                pts = parse_pos_pairs(pl.text)
                if len(pts) >= 3:
                    rings.append(pts)
    return rings


def polygon_area_centroid(ring: list[tuple[float, float]]) -> tuple[float, float, float]:
    if len(ring) < 3:
        return 0.0, 0.0, 0.0
    pts = ring if ring[0] == ring[-1] else ring + [ring[0]]
    a2 = 0.0
    cx = 0.0
    cy = 0.0
    for i in range(len(pts) - 1):
        x0, y0 = pts[i]
        x1, y1 = pts[i + 1]
        cross = x0 * y1 - x1 * y0
        a2 += cross
        cx += (x0 + x1) * cross
        cy += (y0 + y1) * cross
    if abs(a2) < 1e-9:
        mx = sum(p[0] for p in ring) / len(ring)
        my = sum(p[1] for p in ring) / len(ring)
        return 0.0, mx, my
    return abs(a2) * 0.5, cx / (3.0 * a2), cy / (3.0 * a2)


def wgs84_to_epsg3067(lat_deg: float, lon_deg: float) -> tuple[float, float]:
    """4th-order Kruger Transverse Mercator projection (GRS80 -> EPSG:3067)."""
    a = 6378137.0
    f = 1.0 / 298.257222101
    k0 = 0.9996
    lon0 = math.radians(27.0)
    false_e = 500000.0
    n = f / (2.0 - f)
    a_term = a / (1.0 + n) * (1.0 + n**2 / 4.0 + n**4 / 64.0)
    a1 = 0.5 * n - (2.0 / 3.0) * n**2 + (5.0 / 16.0) * n**3 + (41.0 / 180.0) * n**4
    a2 = (13.0 / 48.0) * n**2 - (3.0 / 5.0) * n**3 + (557.0 / 1440.0) * n**4
    a3 = (61.0 / 240.0) * n**3 - (103.0 / 140.0) * n**4
    a4 = (49561.0 / 161280.0) * n**4

    phi = math.radians(lat_deg)
    lam = math.radians(lon_deg)
    sin_phi = math.sin(phi)
    con = 2.0 * math.sqrt(n) / (1.0 + n)
    t = math.sinh(math.atanh(sin_phi) - con * math.atanh(con * sin_phi))
    xi_p = math.atan(t / math.cos(lam - lon0))
    eta_p = math.atanh(math.sin(lam - lon0) / math.sqrt(1.0 + t * t))

    xi = (
        xi_p
        + a1 * math.sin(2 * xi_p) * math.cosh(2 * eta_p)
        + a2 * math.sin(4 * xi_p) * math.cosh(4 * eta_p)
        + a3 * math.sin(6 * xi_p) * math.cosh(6 * eta_p)
        + a4 * math.sin(8 * xi_p) * math.cosh(8 * eta_p)
    )
    eta = (
        eta_p
        + a1 * math.cos(2 * xi_p) * math.sinh(2 * eta_p)
        + a2 * math.cos(4 * xi_p) * math.sinh(4 * eta_p)
        + a3 * math.cos(6 * xi_p) * math.sinh(6 * eta_p)
        + a4 * math.cos(8 * xi_p) * math.sinh(8 * eta_p)
    )
    return false_e + k0 * a_term * eta, k0 * a_term * xi


def query_nominatim(query: str) -> dict[str, Any] | None:
    url = f"{NOMINATIM_URL}?{urllib.parse.urlencode({'q': query, 'format': 'json', 'limit': '1'})}"
    req = urllib.request.Request(url, headers={"User-Agent": USER_AGENT})
    try:
        with urllib.request.urlopen(req, timeout=12) as resp:
            items = json.loads(resp.read().decode("utf-8"))
        if not items:
            return None
        row = items[0]
        lat = float(row["lat"])
        lon = float(row["lon"])
        e, n = wgs84_to_epsg3067(lat, lon)
        return {
            "query": query,
            "osm_ref": f"{row.get('osm_type', '')}/{row.get('osm_id', '')}",
            "lat": round(lat, 7),
            "lon": round(lon, 7),
            "e": round(e, 3),
            "n": round(n, 3),
        }
    except Exception:
        return None


def chunk_index(local_x: float, local_z: float) -> tuple[int, int]:
    return math.floor(local_x / CHUNK_SIZE_M), math.floor(local_z / CHUNK_SIZE_M)


def parse_year(raw: str) -> int | None:
    s = raw.strip()
    if not s:
        return None
    m = re.search(r"(\d{4})$", s)
    if not m:
        return None
    return int(m.group(1))


def clean_ring_for_godot(ring: list[tuple[float, float]]) -> list[tuple[float, float]]:
    if len(ring) >= 2 and math.hypot(ring[0][0] - ring[-1][0], ring[0][1] - ring[-1][1]) < 1e-4:
        ring = ring[:-1]
    dedup: list[tuple[float, float]] = []
    for p in ring:
        if not dedup or math.hypot(p[0] - dedup[-1][0], p[1] - dedup[-1][1]) >= 0.05:
            dedup.append(p)
    return dedup


def interpolate_n2000_idw(
    e: float,
    n: float,
    samples: list[tuple[float, float, float]],
    k: int = 12,
    power: float = 2.0,
) -> tuple[float, float]:
    """Deterministic global N2000 IDW interpolation purely as a function of (E, N).

    Because every chunk evaluates shared boundary vertices at identical global (E, N)
    against the identical global sample set, adjacent chunks match to 0.000 m.
    """
    dists: list[tuple[float, float]] = []
    for se, sn, sz in samples:
        d2 = (e - se) ** 2 + (n - sn) ** 2
        if d2 < 1e-4:
            return sz, 0.0
        dists.append((d2, sz))
    dists.sort(key=lambda item: item[0])
    nearest = dists[:k]
    min_dist = math.sqrt(nearest[0][0])
    w_sum = 0.0
    wz_sum = 0.0
    half_p = power * 0.5
    for d2, sz in nearest:
        w = 1.0 / (d2**half_p)
        w_sum += w
        wz_sum += w * sz
    return wz_sum / w_sum, min_dist


def build_geodata(root: pathlib.Path) -> None:
    out_dir = geodata_dir(root)
    chunks_dir = out_dir / "chunks"
    chunks_dir.mkdir(parents=True, exist_ok=True)
    for old_chunk in chunks_dir.glob("c_*.json"):
        old_chunk.unlink()

    # 1. Auransilta origin from City of Turku GIS:Katualueet
    xml_aura = wfs_bbox("GIS:Katualueet", 239865.0, 6710685.0, 239912.0, 6710745.0, max_features=200)
    root_aura = ET.fromstring(xml_aura)
    aura_parts: list[dict[str, Any]] = []
    tot_area = 0.0
    sum_cx = 0.0
    sum_cy = 0.0
    central_deck: dict[str, Any] | None = None

    for fm in root_aura.findall(".//GIS:Katualueet", NS):
        if fm.findtext("GIS:Kadunnimi", "", NS) != "Auransilta":
            continue
        fid = fm.findtext("GIS:Id", "", NS).strip()
        laji = fm.findtext("GIS:Katuosalaji", "", NS).strip()
        mat = fm.findtext("GIS:Pintamateriaali", "", NS).strip()
        rings = parse_exterior_rings(fm)
        if not rings:
            continue
        ring = max(rings, key=lambda r: polygon_area_centroid(r)[0])
        ar, cx, cy = polygon_area_centroid(ring)
        part_info = {
            "id": fid,
            "kind": laji,
            "surface": mat,
            "area_m2": round(ar, 3),
            "centroid_e": round(cx, 3),
            "centroid_n": round(cy, 3),
            "ring_epsg3067": clean_ring_for_godot(ring),
        }
        aura_parts.append(part_info)
        tot_area += ar
        sum_cx += ar * cx
        sum_cy += ar * cy
        if fid == "94155143":
            central_deck = part_info

    if not aura_parts or tot_area <= 0.0:
        raise RuntimeError("Failed to fetch Auransilta bridge parts from Turku WFS.")

    e0 = round(sum_cx / tot_area, 3)
    n0 = round(sum_cy / tot_area, 3)
    central_diff_m = (
        math.hypot(e0 - central_deck["centroid_e"], n0 - central_deck["centroid_n"])
        if central_deck
        else 0.0
    )

    # 2. Corridor bounding box in EPSG:3067 (+120 m pad for boundary elevation samples)
    corridor_min_x = min(CHUNK_X_RANGE) * CHUNK_SIZE_M
    corridor_max_x = (max(CHUNK_X_RANGE) + 1) * CHUNK_SIZE_M
    corridor_min_z = min(CHUNK_Z_RANGE) * CHUNK_SIZE_M
    corridor_max_z = (max(CHUNK_Z_RANGE) + 1) * CHUNK_SIZE_M

    pad = 120.0
    e_min = e0 + corridor_min_x - pad
    e_max = e0 + corridor_max_x + pad
    n_min = n0 - corridor_max_z - pad
    n_max = n0 - corridor_min_z + pad

    # 3. Elevation points & contours (N2000)
    kp_elems = tiled_wfs_query("GIS:Kanta_Korkeuspiste", e_min, n_min, e_max, n_max, tile_m=250.0)
    kk_elems = tiled_wfs_query("GIS:Kanta_Korkeuskayra", e_min, n_min, e_max, n_max, tile_m=250.0)

    spot_samples: list[tuple[float, float, float]] = []
    contour_samples: list[tuple[float, float, float]] = []
    seen_pts: set[tuple[int, int]] = set()

    for fm in kp_elems:
        z_txt = fm.findtext("GIS:Z-arvo", "", NS).strip()
        pos_txt = fm.findtext(".//gml:pos", "", NS).strip()
        if not z_txt or not pos_txt:
            continue
        vals = [float(v) for v in pos_txt.split()]
        if len(vals) >= 2:
            se, sn, sz = vals[0], vals[1], float(z_txt)
            key = (round(se * 100), round(sn * 100))
            if key not in seen_pts:
                seen_pts.add(key)
                spot_samples.append((se, sn, sz))

    for fm in kk_elems:
        z_txt = fm.findtext("GIS:Z-arvo", "", NS).strip()
        if not z_txt:
            continue
        sz = float(z_txt)
        for pl in fm.findall(".//gml:posList", NS):
            if not pl.text:
                continue
            for se, sn in parse_pos_pairs(pl.text):
                key = (round(se * 100), round(sn * 100))
                if key not in seen_pts:
                    seen_pts.add(key)
                    contour_samples.append((se, sn, sz))

    all_elev_samples = spot_samples + contour_samples
    if len(all_elev_samples) < 100:
        raise RuntimeError(f"Too few N2000 elevation samples fetched: {len(all_elev_samples)}")

    # 4. Pre-1911 Buildings from GIS:Rakennukset
    bld_elems = tiled_wfs_query("GIS:Rakennukset", e0 + corridor_min_x, n0 - corridor_max_z, e0 + corridor_max_x, n0 - corridor_min_z, tile_m=250.0)
    buildings_by_prt: dict[str, dict[str, Any]] = {}
    bld_stats = {"total_fetched": 0, "kept_pre_1911": 0, "skipped_post_1911": 0, "skipped_missing_year": 0}

    for fm in bld_elems:
        prt = fm.findtext("GIS:PysyvaRakennusTunnus", "", NS).strip()
        if not prt or prt in buildings_by_prt:
            continue
        bld_stats["total_fetched"] += 1
        yr_raw = fm.findtext("GIS:Valmistunut", "", NS).strip()
        yr = parse_year(yr_raw)
        if yr is None:
            bld_stats["skipped_missing_year"] += 1
            continue
        if yr > HISTORICAL_CUTOFF_YEAR:
            bld_stats["skipped_post_1911"] += 1
            continue

        rings = parse_exterior_rings(fm)
        if not rings:
            continue
        ring = max(rings, key=lambda r: polygon_area_centroid(r)[0])
        cleaned = clean_ring_for_godot(ring)
        if len(cleaned) < 3:
            continue

        ar, ce, cn = polygon_area_centroid(cleaned)
        lx, lz = ce - e0, n0 - cn
        ocx, ocz = chunk_index(lx, lz)
        if ocx not in CHUNK_X_RANGE or ocz not in CHUNK_Z_RANGE:
            continue

        touched: set[tuple[int, int]] = {(ocx, ocz)}
        footprint_local: list[list[float]] = []
        for ve, vn in cleaned:
            vx = ve - e0
            vz = n0 - vn
            touched.add(chunk_index(vx, vz))
            footprint_local.append([round(vx, 3), round(vz, 3)])

        base_z, _ = interpolate_n2000_idw(ce, cn, all_elev_samples)
        floors_txt = fm.findtext("GIS:Kerrosluku", "", NS).strip()
        try:
            floors = int(floors_txt) if floors_txt else 1
        except ValueError:
            floors = 1
        est_height = round(max(4.0, floors * 3.5), 2)
        if prt == "103371570S":  # Turku Cathedral has Nave + Tower; keep documented massing placeholder note
            est_height = 24.0

        addr_name = fm.findtext("GIS:Osoitenimi_fi", "", NS).strip()
        addr_num = fm.findtext("GIS:Osoitenumero", "", NS).strip()
        addr = f"{addr_name} {addr_num}".strip() or f"PRT {prt}"

        bld_stats["kept_pre_1911"] += 1
        buildings_by_prt[prt] = {
            "feature_id": f"vtj_prt:{prt}",
            "vtj_prt": prt,
            "source_id": "turku_wfs_rakennukset",
            "address_fi": addr,
            "construction_date_raw": yr_raw,
            "construction_year": yr,
            "floor_count": floors,
            "floor_level": 0,
            "anchor_epsg3067": [round(ce, 3), round(cn, 3)],
            "anchor_local_xz": [round(lx, 3), round(lz, 3)],
            "owner_chunk": [ocx, ocz],
            "touched_chunks": [list(c) for c in sorted(touched)],
            "crosses_chunk_boundary": len(touched) > 1,
            "base_height_n2000_m": round(base_z, 3),
            "estimated_roof_height_m": est_height,
            "height_is_estimated": True,
            "footprint_area_m2": round(ar, 2),
            "footprint_local_xz": footprint_local,
        }

    # 5. Bridges (Auransilta 1907, Tuomiokirkkosilta 1904)
    bridges: list[dict[str, Any]] = []
    # Auransilta (already queried)
    aura_all_pts: list[tuple[float, float]] = [p for part in aura_parts for p in part["ring_epsg3067"]]
    aura_touched = sorted({chunk_index(pe - e0, n0 - pn) for pe, pn in aura_all_pts})
    aura_ocx, aura_ocz = chunk_index(0.0, 0.0)
    aura_base_z, _ = interpolate_n2000_idw(e0, n0, all_elev_samples)
    bridges.append(
        {
            "feature_id": "turku_bridge:auransilta",
            "name": "Auransilta",
            "built_year": 1907,
            "source_id": "turku_wfs_katualueet",
            "source_feature_ids": [p["id"] for p in aura_parts],
            "anchor_epsg3067": [e0, n0],
            "anchor_local_xz": [0.0, 0.0],
            "owner_chunk": [aura_ocx, aura_ocz],
            "touched_chunks": [list(c) for c in aura_touched],
            "crosses_chunk_boundary": len(aura_touched) > 1,
            "deck_height_n2000_m": round(aura_base_z, 3),
            "parts_local_xz": [
                [[round(pe - e0, 3), round(n0 - pn, 3)] for pe, pn in part["ring_epsg3067"]]
                for part in aura_parts
            ],
        }
    )

    # Tuomiokirkkosilta
    xml_tk = wfs_bbox("GIS:Katualueet", 240180.0, 6711060.0, 240242.0, 6711140.0, max_features=100)
    root_tk = ET.fromstring(xml_tk)
    tk_parts: list[dict[str, Any]] = []
    tk_area = 0.0
    tk_cx = 0.0
    tk_cy = 0.0
    for fm in root_tk.findall(".//GIS:Katualueet", NS):
        if fm.findtext("GIS:Kadunnimi", "", NS) != "Tuomiokirkkosilta":
            continue
        fid = fm.findtext("GIS:Id", "", NS).strip()
        rings = parse_exterior_rings(fm)
        if not rings:
            continue
        ring = max(rings, key=lambda r: polygon_area_centroid(r)[0])
        ar, cx, cy = polygon_area_centroid(ring)
        tk_parts.append({"id": fid, "ring_epsg3067": clean_ring_for_godot(ring)})
        tk_area += ar
        tk_cx += ar * cx
        tk_cy += ar * cy

    if not tk_parts or tk_area <= 0.0:
        raise RuntimeError("Failed to fetch Tuomiokirkkosilta parts from Turku WFS.")
    tk_e = round(tk_cx / tk_area, 3)
    tk_n = round(tk_cy / tk_area, 3)
    tk_lx, tk_lz = round(tk_e - e0, 3), round(n0 - tk_n, 3)
    tk_ocx, tk_ocz = chunk_index(tk_lx, tk_lz)
    tk_all_pts = [p for part in tk_parts for p in part["ring_epsg3067"]]
    tk_touched = sorted({chunk_index(pe - e0, n0 - pn) for pe, pn in tk_all_pts})
    tk_base_z, _ = interpolate_n2000_idw(tk_e, tk_n, all_elev_samples)
    bridges.append(
        {
            "feature_id": "turku_bridge:tuomiokirkkosilta",
            "name": "Tuomiokirkkosilta",
            "built_year": 1904,
            "source_id": "turku_wfs_katualueet",
            "source_feature_ids": [p["id"] for p in tk_parts],
            "anchor_epsg3067": [tk_e, tk_n],
            "anchor_local_xz": [tk_lx, tk_lz],
            "owner_chunk": [tk_ocx, tk_ocz],
            "touched_chunks": [list(c) for c in tk_touched],
            "crosses_chunk_boundary": len(tk_touched) > 1,
            "deck_height_n2000_m": round(tk_base_z, 3),
            "parts_local_xz": [
                [[round(pe - e0, 3), round(n0 - pn, 3)] for pe, pn in part["ring_epsg3067"]]
                for part in tk_parts
            ],
        }
    )

    # 6. Aurajoki water polygons (Kanta_Vesikohde_alueet)
    water_elems = tiled_wfs_query(
        "GIS:Kanta_Vesikohde_alueet",
        e0 + corridor_min_x,
        n0 - corridor_max_z,
        e0 + corridor_max_x,
        n0 - corridor_min_z,
        tile_m=250.0,
    )
    water_features: list[dict[str, Any]] = []
    for fm in water_elems:
        gid = fm.attrib.get(f"{{{NS['gml']}}}id") or fm.attrib.get("gml:id") or ""
        laji = fm.findtext("GIS:LajinNimi", "", NS).strip()
        rings = parse_exterior_rings(fm)
        if not rings or not gid:
            continue
        ring = clean_ring_for_godot(max(rings, key=lambda r: polygon_area_centroid(r)[0]))
        if len(ring) < 3:
            continue
        _, ce, cn = polygon_area_centroid(ring)
        lx, lz = ce - e0, n0 - cn
        ocx, ocz = chunk_index(lx, lz)
        if ocx not in CHUNK_X_RANGE or ocz not in CHUNK_Z_RANGE:
            continue
        touched = sorted({chunk_index(pe - e0, n0 - pn) for pe, pn in ring})
        water_features.append(
            {
                "feature_id": f"turku_water:{gid}",
                "source_id": "turku_wfs_vesikohde",
                "kind": laji,
                "owner_chunk": [ocx, ocz],
                "touched_chunks": [list(c) for c in touched],
                "crosses_chunk_boundary": len(touched) > 1,
                "polygon_local_xz": [[round(pe - e0, 3), round(n0 - pn, 3)] for pe, pn in ring],
            }
        )

    # 7. Independent Control Points (Turku WFS vs Nominatim/OSM WGS84 -> EPSG:3067)
    cathedral = buildings_by_prt.get("103371570S")
    town_hall = buildings_by_prt.get("1032958849")
    old_academy = buildings_by_prt.get("103371569R")
    if not cathedral or not town_hall or not old_academy:
        raise RuntimeError("Missing required pre-1911 landmark building from WFS.")

    # Kauppatori square bbox center from WFS
    xml_kt = wfs_bbox("GIS:Katualueet", 239660.0, 6710980.0, 239860.0, 6711165.0, max_features=100)
    root_kt = ET.fromstring(xml_kt)
    kt_pts: list[tuple[float, float]] = []
    for fm in root_kt.findall(".//GIS:Katualueet", NS):
        if fm.findtext("GIS:Kadunnimi", "", NS) == "Kauppatori":
            for ring in parse_exterior_rings(fm):
                kt_pts.extend(ring)
    kt_e = round((min(p[0] for p in kt_pts) + max(p[0] for p in kt_pts)) * 0.5, 3)
    kt_n = round((min(p[1] for p in kt_pts) + max(p[1] for p in kt_pts)) * 0.5, 3)

    control_specs = [
        ("auransilta", "Auransilta (origo, 1907)", "turku_wfs_katualueet", e0, n0, "Auransilta, Turku"),
        (
            "turun_tuomiokirkko",
            "Turun tuomiokirkko (1300)",
            "turku_wfs_rakennukset:103371570S",
            cathedral["anchor_epsg3067"][0],
            cathedral["anchor_epsg3067"][1],
            "Turun tuomiokirkko, Turku",
        ),
        (
            "turun_kaupungintalo",
            "Turun kaupungintalo (1811)",
            "turku_wfs_rakennukset:1032958849",
            town_hall["anchor_epsg3067"][0],
            town_hall["anchor_epsg3067"][1],
            "Turun kaupungintalo, Turku",
        ),
        (
            "tuomiokirkkosilta",
            "Tuomiokirkkosilta (1904)",
            "turku_wfs_katualueet",
            tk_e,
            tk_n,
            "Tuomiokirkkosilta, Turku",
        ),
        (
            "vanha_akatemiatalo",
            "Vanha Akatemiatalo (1816)",
            "turku_wfs_rakennukset:103371569R",
            old_academy["anchor_epsg3067"][0],
            old_academy["anchor_epsg3067"][1],
            "Vanha Akatemiatalo, Turku",
        ),
        (
            "turun_kauppatori",
            "Turun kauppatori",
            "turku_wfs_katualueet",
            kt_e,
            kt_n,
            "Turun kauppatori, Turku",
        ),
    ]

    control_points: list[dict[str, Any]] = []
    for cp_id, name, prim_src, pe, pn, nom_q in control_specs:
        nom = query_nominatim(nom_q)
        time.sleep(1.05)
        lx, lz = round(pe - e0, 3), round(n0 - pn, 3)
        ocx, ocz = chunk_index(lx, lz)
        if nom:
            res_m = round(math.hypot(pe - nom["e"], pn - nom["n"]), 3)
            control_points.append(
                {
                    "id": cp_id,
                    "name": name,
                    "primary_source": prim_src,
                    "primary_epsg3067": [pe, pn],
                    "local_xz": [lx, lz],
                    "chunk": [ocx, ocz],
                    "cross_check_source": f"osm_nominatim:{nom['osm_ref']}",
                    "cross_check_wgs84": [nom["lat"], nom["lon"]],
                    "cross_check_epsg3067": [nom["e"], nom["n"]],
                    "residual_m": res_m,
                }
            )
        else:
            control_points.append(
                {
                    "id": cp_id,
                    "name": name,
                    "primary_source": prim_src,
                    "primary_epsg3067": [pe, pn],
                    "local_xz": [lx, lz],
                    "chunk": [ocx, ocz],
                    "cross_check_source": None,
                    "cross_check_wgs84": None,
                    "cross_check_epsg3067": None,
                    "residual_m": None,
                }
            )

    # 8. Build sparse 150x150 m chunks with seamless 10 m N2000 elevation grid
    blds_by_chunk: dict[tuple[int, int], list[dict[str, Any]]] = {}
    for b in sorted(buildings_by_prt.values(), key=lambda x: x["feature_id"]):
        key = (b["owner_chunk"][0], b["owner_chunk"][1])
        blds_by_chunk.setdefault(key, []).append(b)

    bridges_by_chunk: dict[tuple[int, int], list[dict[str, Any]]] = {}
    for br in bridges:
        key = (br["owner_chunk"][0], br["owner_chunk"][1])
        bridges_by_chunk.setdefault(key, []).append(br)

    water_by_chunk: dict[tuple[int, int], list[dict[str, Any]]] = {}
    for w in water_features:
        key = (w["owner_chunk"][0], w["owner_chunk"][1])
        water_by_chunk.setdefault(key, []).append(w)

    # Sample count per chunk from raw Turku WFS N2000 points
    samples_per_chunk: dict[tuple[int, int], int] = {}
    for se, sn, _ in all_elev_samples:
        cx, cz = chunk_index(se - e0, n0 - sn)
        samples_per_chunk[(cx, cz)] = samples_per_chunk.get((cx, cz), 0) + 1

    registry_entries: list[dict[str, Any]] = []
    for cx in CHUNK_X_RANGE:
        for cz in CHUNK_Z_RANGE:
            ckey = (cx, cz)
            chunk_blds = blds_by_chunk.get(ckey, [])
            chunk_bridges = bridges_by_chunk.get(ckey, [])
            chunk_water = water_by_chunk.get(ckey, [])
            raw_sample_count = samples_per_chunk.get(ckey, 0)

            # Sparse registry: omit truly empty chunks with no samples or features
            if raw_sample_count == 0 and not chunk_blds and not chunk_bridges and not chunk_water:
                continue

            min_x = cx * CHUNK_SIZE_M
            max_x = min_x + CHUNK_SIZE_M
            min_z = cz * CHUNK_SIZE_M
            max_z = min_z + CHUNK_SIZE_M

            heights: list[float] = []
            max_nearest_dist = 0.0
            for iz in range(GRID_SAMPLES_PER_AXIS):
                wz = min_z + iz * GRID_STEP_M
                vn = n0 - wz
                for ix in range(GRID_SAMPLES_PER_AXIS):
                    wx = min_x + ix * GRID_STEP_M
                    ve = e0 + wx
                    hz, nd = interpolate_n2000_idw(ve, vn, all_elev_samples)
                    heights.append(round(hz, 4))
                    if nd > max_nearest_dist:
                        max_nearest_dist = nd

            # Uncertainty: baseline Turku Kantakartta ~0.2m + IDW interpolation spread (MML 2m DEM open)
            uncertainty_m = round(max(0.25, min(2.5, 0.20 + max_nearest_dist * 0.025)), 3)
            chunk_id_str = f"c_{cx}_{cz}"
            chunk_rel_path = f"res://expansions/zone_tuomiokirkko/geodata/chunks/{chunk_id_str}.json"
            chunk_file = chunks_dir / f"{chunk_id_str}.json"

            chunk_payload = {
                "schema_version": 1,
                "chunk_id": chunk_id_str,
                "chunk_x": cx,
                "chunk_z": cz,
                "chunk_size_m": CHUNK_SIZE_M,
                "local_bounds_xz": {
                    "min_x": min_x,
                    "max_x": max_x,
                    "min_z": min_z,
                    "max_z": max_z,
                },
                "epsg3067_bounds": {
                    "min_e": round(e0 + min_x, 3),
                    "max_e": round(e0 + max_x, 3),
                    "min_n": round(n0 - max_z, 3),
                    "max_n": round(n0 - min_z, 3),
                },
                "elevation": {
                    "vertical_datum": "N2000",
                    "source_id": "turku_wfs_korkeuspiste_korkeuskayra",
                    "grid_step_m": GRID_STEP_M,
                    "grid_width": GRID_SAMPLES_PER_AXIS,
                    "grid_height": GRID_SAMPLES_PER_AXIS,
                    "raw_sample_count_in_chunk": raw_sample_count,
                    "max_nearest_sample_dist_m": round(max_nearest_dist, 2),
                    "uncertainty_m": uncertainty_m,
                    "min_height_m": min(heights),
                    "max_height_m": max(heights),
                    "heights_m": heights,
                },
                "buildings": chunk_blds,
                "bridges": chunk_bridges,
                "water_areas": chunk_water,
            }
            chunk_file.write_text(json.dumps(chunk_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

            registry_entries.append(
                {
                    "chunk_id": chunk_id_str,
                    "chunk_x": cx,
                    "chunk_z": cz,
                    "resource_path": chunk_rel_path,
                    "building_count": len(chunk_blds),
                    "bridge_count": len(chunk_bridges),
                    "water_count": len(chunk_water),
                    "raw_sample_count": raw_sample_count,
                    "min_height_m": min(heights),
                    "max_height_m": max(heights),
                }
            )

    # 9. Emit contract, registry, and sources manifest
    today_iso = datetime.date.today().isoformat()
    contract_payload = {
        "schema_version": 1,
        "crs": "EPSG:3067",
        "crs_name": "ETRS89 / TM35FIN",
        "vertical_datum": "N2000",
        "scale_meters_per_unit": 1.0,
        "chunk_size_m": CHUNK_SIZE_M,
        "local_axes": {
            "x": "east_meters (E - E0)",
            "z": "south_meters (N0 - N)",
            "y": "n2000_height_meters (separate from integer floor_level -1..2)",
        },
        "origin": {
            "landmark": "Auransilta (Turku, opened 1907)",
            "method": "area_weighted_centroid_of_3_bridge_polygons",
            "source_id": "turku_wfs_katualueet",
            "source_feature_ids": [p["id"] for p in aura_parts],
            "e0": e0,
            "n0": n0,
            "central_deck_94155143_e": central_deck["centroid_e"] if central_deck else e0,
            "central_deck_94155143_n": central_deck["centroid_n"] if central_deck else n0,
            "central_deck_offset_uncertainty_m": round(central_diff_m, 3),
        },
        "water_surface_n2000_m": None,
        "water_surface_reference_estimate_m": 0.35,
        "water_surface_note": "1911 Aurajoki water surface is NOT locked to 0.0 m; Baltic sea-level variation (~-0.5..+1.0 m) and ~0.5 m post-glacial land uplift since 1911 keep historical water level separate until hydrographic confirmation.",
        "historical_map_georef_path": (
            MERCATOR_GEOREF_RES_PATH if (out_dir / "maps" / "turku_mercator_1913_1914.jpg").exists() else None
        ),
        "world_map_bounds_local_xz": {
            "min_x": corridor_min_x,
            "max_x": corridor_max_x,
            "min_z": corridor_min_z,
            "max_z": corridor_max_z,
        },
        "control_points": control_points,
    }
    (out_dir / "turku_geodata_contract.json").write_text(
        json.dumps(contract_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    registry_payload = {
        "schema_version": 1,
        "contract_path": "res://expansions/zone_tuomiokirkko/geodata/turku_geodata_contract.json",
        "sparse_grid": True,
        "chunk_size_m": CHUNK_SIZE_M,
        "neighborhood_radius_chunks": 1,
        "historical_cutoff_year": HISTORICAL_CUTOFF_YEAR,
        "building_stats": bld_stats,
        "chunk_count": len(registry_entries),
        "chunks": registry_entries,
    }
    (out_dir / "turku_geodata_registry.json").write_text(
        json.dumps(registry_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    sources_payload = {
        "schema_version": 1,
        "generated_on": today_iso,
        "verified_sources": [
            {
                "source_id": "turku_wfs_katualueet",
                "provider": "Turun kaupunki (Kaupunkiympäristö)",
                "service": f"{WFS_URL} (WFS 1.1.0, GIS:Katualueet, EPSG:3067)",
                "license": "CC BY 4.0 (Turun avoin paikkatietorajapinta)",
                "accessed_on": today_iso,
                "accuracy_note": "Kantakarttapohjainen kunnallistekninen aineisto (~0.05-0.3 m sijaintitarkkuus).",
                "used_for": ["Auransilta origo (1907)", "Tuomiokirkkosilta (1904)", "Kauppatori kontrollipiste"],
            },
            {
                "source_id": "turku_wfs_rakennukset",
                "provider": "Turun kaupunki (Kaupunkiympäristö)",
                "service": f"{WFS_URL} (WFS 1.1.0, GIS:Rakennukset, EPSG:3067)",
                "license": "CC BY 4.0",
                "accessed_on": today_iso,
                "accuracy_note": "Sisältää pysyvän rakennustunnuksen (VTJ-PRT) ja Valmistunut-vuoden. Suodatettu <= 1911; ei sisällä vuoden 1911 jälkeen purettuja puutaloja.",
                "used_for": ["Säilyneet <=1911 rakennukset ja pysyvät tunnisteet"],
            },
            {
                "source_id": "turku_wfs_korkeuspiste_korkeuskayra",
                "provider": "Turun kaupunki (Kaupunkiympäristö)",
                "service": f"{WFS_URL} (WFS 1.1.0, GIS:Kanta_Korkeuspiste & GIS:Kanta_Korkeuskayra, EPSG:3067 / N2000)",
                "license": "CC BY 4.0",
                "accessed_on": today_iso,
                "accuracy_note": f"{len(spot_samples)} korkeuspistettä + {len(contour_samples)} korkeuskäyräpistettä N2000-järjestelmässä; 10 m ruudukko interpoloitu IDW:llä.",
                "used_for": ["10 m N2000-korkeusruudukko ilman saumavirheitä"],
            },
            {
                "source_id": "turku_wfs_vesikohde",
                "provider": "Turun kaupunki (Kaupunkiympäristö)",
                "service": f"{WFS_URL} (WFS 1.1.0, GIS:Kanta_Vesikohde_alueet, EPSG:3067)",
                "license": "CC BY 4.0",
                "accessed_on": today_iso,
                "accuracy_note": "Nykyinen Aurajoen vesialuerajaus; vuoden 1911 rantatäyttöjen oikaisu odottaa historiallista asemakarttaa.",
                "used_for": ["Aurajoen vesialuepolygonit"],
            },
            {
                "source_id": "osm_nominatim",
                "provider": "OpenStreetMap / Nominatim",
                "service": NOMINATIM_URL,
                "license": "ODbL 1.0",
                "accessed_on": today_iso,
                "accuracy_note": "Riippumaton WGS84->EPSG:3067 ristitarkistus maamerkeille.",
                "used_for": ["Kontrollipisteiden residuaalitarkistus"],
            },
        ],
        "missing_sources": [
            {
                "source_id": "mercator_1913_1914_asemakartta",
                "description": "Georeferoitu Mercatorin Turun asemakartta 1913-1914 (puuttuvat puretut 1911 rakennukset ja vuoden 1911 rantaviivat).",
                "status": "MISSING_IN_REPO_AND_OPEN_API",
                "impact": "Nykyisestä aineistosta puuttuvat vuoden 1911 jälkeen puretut korttelirakennukset; vain säilyneet <=1911 rakennukset mukana.",
            },
            {
                "source_id": "mml_dem_2m_10m",
                "description": "Maanmittauslaitoksen Korkeusmalli 2 m / 10 m (GeoTIFF / ASCII Grid, N2000, CC BY 4.0).",
                "status": "MISSING_API_KEY_OR_OWNER_DELIVERY",
                "impact": "MML WCS/WMTS vaatii käyttäjäkohtaisen API-avaimen (HTTP 401 ilman avainta). N2000ElevationTile.LoadFromEsriAsciiGrid tukee suoraa .asc-latausta kun aineisto toimitetaan.",
            },
        ],
    }
    (out_dir / "sources_manifest.json").write_text(
        json.dumps(sources_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    if (out_dir / "maps" / "turku_mercator_1913_1914.jpg").exists():
        build_historical_map_georef(root)
    print(
        f"Generated P5.5 geodata: chunks={len(registry_entries)}, "
        f"pre1911_buildings={bld_stats['kept_pre_1911']}, "
        f"bridges={len(bridges)}, water={len(water_features)}, "
        f"elev_samples={len(all_elev_samples)} ({len(spot_samples)} pts + {len(contour_samples)} contour verts)"
    )


def parse_jpeg_size(data: bytes) -> tuple[int, int]:
    """Read (width, height) from a JPEG byte buffer using stdlib SOF marker scanning."""
    if len(data) < 4 or data[0:2] != b"\xff\xd8":
        raise ValueError("Not a valid JPEG header.")
    sof_markers = {0xC0, 0xC1, 0xC2, 0xC3, 0xC5, 0xC6, 0xC7, 0xC9, 0xCA, 0xCB, 0xCD, 0xCE, 0xCF}
    pos = 2
    n = len(data)
    while pos + 1 < n:
        while pos < n and data[pos] == 0xFF:
            pos += 1
        if pos >= n:
            break
        marker = data[pos]
        pos += 1
        if marker in (0xD8, 0xD9) or (0xD0 <= marker <= 0xD7) or marker == 0x01:
            continue
        if pos + 2 > n:
            break
        seg_len = struct.unpack(">H", data[pos : pos + 2])[0]
        if marker in sof_markers:
            if pos + 7 > n:
                break
            height, width = struct.unpack(">HH", data[pos + 3 : pos + 7])
            return int(width), int(height)
        pos += seg_len
    raise ValueError("JPEG SOF dimension marker not found.")


def _solve_3x3(mat: list[list[float]], rhs: list[float]) -> list[float]:
    aug = [mat[r][:] + [rhs[r]] for r in range(3)]
    for col in range(3):
        piv = max(range(col, 3), key=lambda r: abs(aug[r][col]))
        aug[col], aug[piv] = aug[piv], aug[col]
        diag = aug[col][col]
        if abs(diag) < 1e-18:
            raise ValueError("Singular matrix in 3x3 affine fit.")
        for r in range(col + 1, 3):
            factor = aug[r][col] / diag
            for c in range(col, 4):
                aug[r][c] -= factor * aug[col][c]
    out = [0.0, 0.0, 0.0]
    for r in range(2, -1, -1):
        out[r] = (aug[r][3] - sum(aug[r][c] * out[c] for c in range(r + 1, 3))) / aug[r][r]
    return out


def _fit_affine_2d(gcps: list[dict[str, Any]]) -> tuple[list[float], list[float]]:
    ata = [[0.0] * 3 for _ in range(3)]
    ate = [0.0, 0.0, 0.0]
    atn = [0.0, 0.0, 0.0]
    for g in gcps:
        px, py = float(g["pixel_xy"][0]), float(g["pixel_xy"][1])
        ev, nv = float(g["epsg3067"][0]), float(g["epsg3067"][1])
        vec = [px, py, 1.0]
        for i in range(3):
            ate[i] += vec[i] * ev
            atn[i] += vec[i] * nv
            for j in range(3):
                ata[i][j] += vec[i] * vec[j]
    return _solve_3x3(ata, ate), _solve_3x3(ata, atn)


def build_historical_map_georef(root: pathlib.Path) -> None:
    out_dir = geodata_dir(root)
    maps_dir = out_dir / "maps"
    map_path = maps_dir / "turku_mercator_1913_1914.jpg"
    if not map_path.exists():
        raise FileNotFoundError(f"Missing historical map image: {map_path}")

    raw_bytes = map_path.read_bytes()
    sha256 = hashlib.sha256(raw_bytes).hexdigest()
    width_px, height_px = parse_jpeg_size(raw_bytes)
    if sha256 != MERCATOR_EXPECTED_SHA256:
        raise RuntimeError(f"Unexpected SHA-256 for {map_path}: {sha256} != {MERCATOR_EXPECTED_SHA256}")

    contract_path = out_dir / "turku_geodata_contract.json"
    contract = json.loads(contract_path.read_text(encoding="utf-8"))
    e0 = float(contract["origin"]["e0"])
    n0 = float(contract["origin"]["n0"])

    ce, cn = _fit_affine_2d(MERCATOR_1914_GCPS)
    # Round forward parameters consistently so .jgw and _georef.json match exactly.
    e_px = round(ce[0], 9)
    e_py = round(ce[1], 9)
    e_offset = round(ce[2], 9)
    n_px = round(cn[0], 9)
    n_py = round(cn[1], 9)
    n_offset = round(cn[2], 9)

    det = e_px * n_py - e_py * n_px
    if abs(det) < 1e-18:
        raise ValueError("Degenerate affine determinant.")
    px_e = n_py / det
    px_n = -e_py / det
    py_e = -n_px / det
    py_n = e_px / det
    px_offset = -(px_e * e_offset + px_n * n_offset)
    py_offset = -(py_e * e_offset + py_n * n_offset)

    scale_x = math.hypot(e_px, n_px)
    scale_y = math.hypot(e_py, n_py)
    # North unit vector (0, +1) mapped to image space (dpx, dpy); clockwise angle from image-up (0, -1).
    north_deg = math.degrees(math.atan2(px_n, -py_n))

    gcp_results: list[dict[str, Any]] = []
    sq_sum = 0.0
    max_res = 0.0
    for g in MERCATOR_1914_GCPS:
        px, py = float(g["pixel_xy"][0]), float(g["pixel_xy"][1])
        ev, nv = float(g["epsg3067"][0]), float(g["epsg3067"][1])
        pe = e_px * px + e_py * py + e_offset
        pn = n_px * px + n_py * py + n_offset
        re_m = pe - ev
        rn_m = pn - nv
        rm = math.hypot(re_m, rn_m)
        sq_sum += rm * rm
        max_res = max(max_res, rm)
        gcp_results.append(
            {
                "id": g["id"],
                "name": g["name"],
                "legend_number": g["legend_number"],
                "source_id": g["source_id"],
                "epsg3067": [ev, nv],
                "pixel_xy": [px, py],
                "predicted_epsg3067": [round(pe, 3), round(pn, 3)],
                "residual_e_m": round(re_m, 3),
                "residual_n_m": round(rn_m, 3),
                "residual_m": round(rm, 3),
            }
        )

    rmse_m = math.sqrt(sq_sum / len(MERCATOR_1914_GCPS))
    rmse_px = rmse_m / scale_x

    corner_pixels = {
        "top_left": (0.0, 0.0),
        "top_right": (float(width_px - 1), 0.0),
        "bottom_left": (0.0, float(height_px - 1)),
        "bottom_right": (float(width_px - 1), float(height_px - 1)),
    }
    corners_en: dict[str, list[float]] = {}
    corners_xz: dict[str, list[float]] = {}
    for key, (cpx, cpy) in corner_pixels.items():
        ce_pt = e_px * cpx + e_py * cpy + e_offset
        cn_pt = n_px * cpx + n_py * cpy + n_offset
        corners_en[key] = [round(ce_pt, 3), round(cn_pt, 3)]
        corners_xz[key] = [round(ce_pt - e0, 3), round(n0 - cn_pt, 3)]

    jgw_lines = [
        f"{e_px:.9f}",
        f"{n_px:.9f}",
        f"{e_py:.9f}",
        f"{n_py:.9f}",
        f"{e_offset:.9f}",
        f"{n_offset:.9f}",
    ]
    (maps_dir / "turku_mercator_1913_1914.jgw").write_text("\n".join(jgw_lines) + "\n", encoding="utf-8")
    (maps_dir / "turku_mercator_1913_1914.prj").write_text(EPSG_3067_WKT + "\n", encoding="utf-8")

    georef_payload = {
        "schema_version": 1,
        "map_id": "turku_mercator_1913_1914",
        "title": "Plankarta öfver Åbo Stad / Turun kaupungin asemakartta (Mercators Handels- och Industri-Kalender 1913–1914)",
        "publication_years": "1913-1914",
        "license": "Public domain (julkaistu 1913–1914; projektin omistajan toimittama arkistoskannaus)",
        "image_resource_path": MERCATOR_MAP_RES_PATH,
        "world_file_path": MERCATOR_JGW_RES_PATH,
        "prj_file_path": MERCATOR_PRJ_RES_PATH,
        "image_sha256": sha256,
        "image_width_px": width_px,
        "image_height_px": height_px,
        "pixel_convention": "0-based pixel centers (px in 0..width-1, py in 0..height-1; UV = (px + 0.5)/width, (py + 0.5)/height)",
        "crs": "EPSG:3067",
        "transform_method": "2d_affine_ols_10_wfs_gcps",
        "affine_pixel_to_epsg3067": {
            "e_px": e_px,
            "e_py": e_py,
            "e_offset": e_offset,
            "n_px": n_px,
            "n_py": n_py,
            "n_offset": n_offset,
        },
        "affine_epsg3067_to_pixel": {
            "px_e": px_e,
            "px_n": px_n,
            "px_offset": px_offset,
            "py_e": py_e,
            "py_n": py_n,
            "py_offset": py_offset,
        },
        "pixel_scale_x_m": round(scale_x, 4),
        "pixel_scale_y_m": round(scale_y, 4),
        "printed_scale_bar_estimate_m_per_px": MERCATOR_SCALE_BAR_ESTIMATE_M_PER_PX,
        "north_clockwise_from_image_up_deg": round(north_deg, 2),
        "rmse_m": round(rmse_m, 3),
        "rmse_px": round(rmse_px, 3),
        "max_residual_m": round(max_res, 3),
        "coverage_corners_epsg3067": corners_en,
        "coverage_corners_local_xz": corners_xz,
        "ground_control_points": gcp_results,
        "digitization_scope_note": "Rasteri georeferoitu P5.5A:ssa (10 WFS-kontrollipistettä). Vuoden 1911 jälkeen purettujen puutalokorttelien ja rantaviivan vektoridigitointi toteutetaan P6-vaiheessa.",
    }
    (maps_dir / "turku_mercator_1913_1914_georef.json").write_text(
        json.dumps(georef_payload, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )

    # Link georef JSON from the coordinate contract.
    contract["historical_map_georef_path"] = MERCATOR_GEOREF_RES_PATH
    contract_path.write_text(json.dumps(contract, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    # Update sources_manifest.json: move Mercator raster into verified_sources and defer vector digitization to P6.
    today_iso = datetime.date.today().isoformat()
    sources_path = out_dir / "sources_manifest.json"
    sources = json.loads(sources_path.read_text(encoding="utf-8"))
    verified = [s for s in sources.get("verified_sources", []) if s.get("source_id") != "mercator_1913_1914_asemakartta"]
    verified.append(
        {
            "source_id": "mercator_1913_1914_asemakartta",
            "provider": "Mercators Handels- och Industri-Kalender (omistajan toimittama arkistoskannaus)",
            "service": MERCATOR_MAP_RES_PATH,
            "license": "Public domain (1913–1914)",
            "accessed_on": today_iso,
            "accuracy_note": (
                f"2000 x 1146 px JPEG, SHA-256 {sha256}, 10 Turku WFS EPSG:3067 kontrollipisteen affiininen sovitus "
                f"(RMSE {rmse_m:.2f} m / {rmse_px:.2f} px, max {max_res:.2f} m, pohjoinen {north_deg:.2f}° myötäpäivään). "
                "Mukana QGIS-yhteensopivat .jgw- ja .prj-sivutiedostot."
            ),
            "used_for": [
                "Georeferoitu historiallinen referenssirasteri (GeodataStudy M-taso)",
                "P6:n purettujen 1911 korttelien ja rantaviivan digitointipohja",
            ],
        }
    )
    missing = [
        s
        for s in sources.get("missing_sources", [])
        if s.get("source_id") not in ("mercator_1913_1914_asemakartta", "mercator_1913_1914_vector_digitization")
    ]
    missing.insert(
        0,
        {
            "source_id": "mercator_1913_1914_vector_digitization",
            "description": "Mercatorin 1913–1914 kartalta purettujen vuoden 1911 rakennusten ja 1911 rantaviivan vektoridigitointi.",
            "status": "DEFERRED_TO_P6_BY_SCOPE",
            "impact": "Georeferoitu rasteri on mukana P5.5A:ssa; vektoripolygonit tuotetaan P6-vaiheessa ennen korttelien mallinnusta.",
        },
    )
    sources["verified_sources"] = verified
    sources["missing_sources"] = missing
    sources_path.write_text(json.dumps(sources, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")

    print(
        f"Generated Mercator 1913-1914 georef: size={width_px}x{height_px} gcps={len(gcp_results)} "
        f"rmse_m={rmse_m:.3f} rmse_px={rmse_px:.3f} max_m={max_res:.3f} north_deg={north_deg:.2f}"
    )


def verify_geodata(root: pathlib.Path) -> int:
    out_dir = geodata_dir(root)
    contract = json.loads((out_dir / "turku_geodata_contract.json").read_text(encoding="utf-8"))
    registry = json.loads((out_dir / "turku_geodata_registry.json").read_text(encoding="utf-8"))

    assert contract["crs"] == "EPSG:3067"
    assert contract["vertical_datum"] == "N2000"
    assert contract["scale_meters_per_unit"] == 1.0
    assert contract["water_surface_n2000_m"] is None, "Water level must NOT be locked to 0.0"

    e0 = float(contract["origin"]["e0"])
    n0 = float(contract["origin"]["n0"])
    chunk_size = float(contract["chunk_size_m"])
    assert chunk_size == CHUNK_SIZE_M

    loaded_chunks: dict[tuple[int, int], dict[str, Any]] = {}
    seen_ids: set[str] = set()
    dup_ids: list[str] = []
    owner_mismatches: list[str] = []
    cross_boundary = 0
    total_buildings = 0

    for entry in registry["chunks"]:
        cx, cz = int(entry["chunk_x"]), int(entry["chunk_z"])
        cpath = out_dir / "chunks" / f"{entry['chunk_id']}.json"
        chunk = json.loads(cpath.read_text(encoding="utf-8"))
        loaded_chunks[(cx, cz)] = chunk

        elev = chunk["elevation"]
        assert elev["vertical_datum"] == "N2000"
        assert len(elev["heights_m"]) == GRID_SAMPLES_PER_AXIS * GRID_SAMPLES_PER_AXIS

        for b in chunk["buildings"]:
            total_buildings += 1
            fid = b["feature_id"]
            if fid in seen_ids:
                dup_ids.append(fid)
            seen_ids.add(fid)
            ax, az = b["anchor_local_xz"]
            calc_cx, calc_cz = chunk_index(ax, az)
            if (calc_cx, calc_cz) != (cx, cz) or b["owner_chunk"] != [cx, cz]:
                owner_mismatches.append(fid)
            if b["crosses_chunk_boundary"]:
                cross_boundary += 1
            assert b["construction_year"] <= HISTORICAL_CUTOFF_YEAR

        for br in chunk["bridges"]:
            fid = br["feature_id"]
            if fid in seen_ids:
                dup_ids.append(fid)
            seen_ids.add(fid)
            assert br["owner_chunk"] == [cx, cz]

    # Seam continuity across every adjacent pair
    max_seam_gap = 0.0
    seam_edges = 0
    for (cx, cz), ch in loaded_chunks.items():
        h = ch["elevation"]["heights_m"]
        n = GRID_SAMPLES_PER_AXIS
        east = loaded_chunks.get((cx + 1, cz))
        if east:
            seam_edges += 1
            eh = east["elevation"]["heights_m"]
            for iz in range(n):
                gap = abs(h[iz * n + (n - 1)] - eh[iz * n + 0])
                max_seam_gap = max(max_seam_gap, gap)
        south = loaded_chunks.get((cx, cz + 1))
        if south:
            seam_edges += 1
            sh = south["elevation"]["heights_m"]
            for ix in range(n):
                gap = abs(h[(n - 1) * n + ix] - sh[0 * n + ix])
                max_seam_gap = max(max_seam_gap, gap)

    assert not dup_ids, f"Duplicate feature IDs: {dup_ids}"
    assert not owner_mismatches, f"Owner chunk mismatches: {owner_mismatches}"
    assert max_seam_gap < 1e-6, f"Seam gap too large: {max_seam_gap}"
    assert "vtj_prt:103371570S" in seen_ids, "Missing Cathedral"
    assert "vtj_prt:103371569R" in seen_ids, "Missing Old Academy"
    assert "vtj_prt:1032958849" in seen_ids, "Missing Town Hall"

    # Verify georeferenced Mercator 1913-1914 map & sidecars
    assert contract.get("historical_map_georef_path") == MERCATOR_GEOREF_RES_PATH
    maps_dir = out_dir / "maps"
    jpg_path = maps_dir / "turku_mercator_1913_1914.jpg"
    jgw_path = maps_dir / "turku_mercator_1913_1914.jgw"
    prj_path = maps_dir / "turku_mercator_1913_1914.prj"
    georef_path = maps_dir / "turku_mercator_1913_1914_georef.json"
    assert jpg_path.exists() and jgw_path.exists() and prj_path.exists() and georef_path.exists()

    actual_sha = hashlib.sha256(jpg_path.read_bytes()).hexdigest()
    assert actual_sha == MERCATOR_EXPECTED_SHA256, f"Map SHA mismatch: {actual_sha}"
    prj_txt = prj_path.read_text(encoding="utf-8")
    assert "ETRS89" in prj_txt and "3067" in prj_txt, "Invalid .prj WKT"

    georef = json.loads(georef_path.read_text(encoding="utf-8"))
    assert georef["crs"] == "EPSG:3067"
    assert georef["image_sha256"] == MERCATOR_EXPECTED_SHA256
    assert len(georef["ground_control_points"]) == 10
    assert float(georef["rmse_m"]) < 5.0
    assert float(georef["max_residual_m"]) < 8.0

    fwd = georef["affine_pixel_to_epsg3067"]
    inv = georef["affine_epsg3067_to_pixel"]
    jgw_vals = [float(line.strip()) for line in jgw_path.read_text(encoding="utf-8").splitlines() if line.strip()]
    assert len(jgw_vals) == 6
    expected_jgw = [fwd["e_px"], fwd["n_px"], fwd["e_py"], fwd["n_py"], fwd["e_offset"], fwd["n_offset"]]
    for got, exp in zip(jgw_vals, expected_jgw):
        assert abs(got - exp) < 1e-6, f"JGW mismatch: {got} vs {exp}"

    max_rt_err = 0.0
    for g in georef["ground_control_points"]:
        px, py = float(g["pixel_xy"][0]), float(g["pixel_xy"][1])
        ev = fwd["e_px"] * px + fwd["e_py"] * py + fwd["e_offset"]
        nv = fwd["n_px"] * px + fwd["n_py"] * py + fwd["n_offset"]
        bpx = inv["px_e"] * ev + inv["px_n"] * nv + inv["px_offset"]
        bpy = inv["py_e"] * ev + inv["py_n"] * nv + inv["py_offset"]
        bev = fwd["e_px"] * bpx + fwd["e_py"] * bpy + fwd["e_offset"]
        bnv = fwd["n_px"] * bpx + fwd["n_py"] * bpy + fwd["n_offset"]
        max_rt_err = max(max_rt_err, math.hypot(bev - ev, bnv - nv))
    assert max_rt_err < 1e-6, f"Georef round-trip error too large: {max_rt_err}"

    print(
        f"PASS verify_geodata | chunks={len(loaded_chunks)} buildings={total_buildings} "
        f"cross_boundary={cross_boundary} seam_edges={seam_edges} max_seam_gap_m={max_seam_gap:.6f} "
        f"origin=({e0:.3f},{n0:.3f}) mercator_gcps={len(georef['ground_control_points'])} "
        f"mercator_rmse_m={float(georef['rmse_m']):.3f}"
    )
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description="Build or verify Projekti Aura P5.5 Turku geodata.")
    parser.add_argument("--verify-only", action="store_true", help="Validate existing JSON files offline.")
    parser.add_argument(
        "--georef-map-only",
        action="store_true",
        help="Generate Mercator 1913-1914 georef JSON/.jgw/.prj and update contract/manifest offline.",
    )
    args = parser.parse_args()

    root = repo_root()
    if args.georef_map_only:
        build_historical_map_georef(root)
    elif not args.verify_only:
        build_geodata(root)
    return verify_geodata(root)


if __name__ == "__main__":
    sys.exit(main())
