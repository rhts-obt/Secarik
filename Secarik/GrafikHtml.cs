// ============================================================================
// FILE        : GrafikHtml.cs
// PERAN       : Generator halaman HTML/CSS/SVG/Canvas 100% offline (tanpa CDN)
//               untuk Statistik Koleksi + Pengetahuan Zettelkasten (CR-022 / D3)
//               serta Knowledge Graph Berarah Interaktif (CR-016 / CR-006 / C2):
//               - Panah berarah untuk tautan Catatan -> Catatan (mendukung 1 arah
//                 maupun 2 arah eksplisit dengan kurva terpisah).
//               - Menyertakan catatan mandiri tanpa buku.
//               - Mode tampilan: Semua relasi | Jaringan catatan | Relasi pustaka lama.
//               - Pencarian simpul, pan, zoom (roda mouse & tombol), drag simpul,
//                 dan klik simpul catatan/buku untuk langsung membukanya di aplikasi.
// ============================================================================

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace AppPerpustakaan
{
    public static class GrafikHtml
    {
        public static string Build(StatistikData stats, GraphData graph, string periode, string view)
        {
            var settings = new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            var now = DateTime.Now;
            string json = JsonConvert.SerializeObject(new
            {
                stats,
                graph,
                periode,
                view,
                nowYear = now.Year,
                nowMonth = now.Month
            }, settings).Replace("</", "<\\/");
            return Template.Replace("__DATA__", json);
        }

        private const string Template = """
<!DOCTYPE html>
<html lang="id">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
:root{
  --canvas:#F3F1EB;
  --surface:#FFFEFA;
  --subtle:#ECECE5;
  --border:#DFE4D9;
  --ink:#252C26;
  --muted:#68746A;
  --primary:#214E3C;
  --primary-soft:#E5EEE5;
  --accent:#B85D3B;
  --accent-soft:#F7EBE2;
  --slate:#526B78;
  --slate-soft:#E7EDF0;
  --gold:#A67C2E;
  --ide:#668775;
  --refnote:#B18C59;
  --cepat:#AE6963;
}
*{box-sizing:border-box}
html,body{margin:0;height:100%;background:var(--canvas);color:var(--ink);font-family:'Segoe UI',system-ui,sans-serif;font-size:14px;user-select:none}
body{display:flex;flex-direction:column;overflow:hidden}
#stat{flex:1;overflow-y:auto;padding:2px 4px 10px 0}
.cards{display:grid;grid-template-columns:repeat(4,1fr);gap:14px;margin-bottom:12px}
.mcard{display:flex;align-items:center;gap:14px;background:var(--surface);border:1px solid var(--border);border-radius:16px;padding:13px 16px}
.mbadge{width:42px;height:42px;border-radius:11px;display:flex;align-items:center;justify-content:center;flex-shrink:0}
.mbadge svg{width:20px;height:20px}
.mlbl{font-size:12px;color:var(--muted);margin-bottom:2px}
.mval{font-family:Georgia,serif;font-size:24px;line-height:1.15;color:var(--ink)}
.msub{font-size:11px;color:var(--muted);margin-top:2px}
.grid2{display:grid;grid-template-columns:1fr 1fr;gap:14px;margin-bottom:12px}
.grid3{display:grid;grid-template-columns:1fr 1fr 1fr;gap:14px;margin-bottom:12px}
.panel{background:var(--surface);border:1px solid var(--border);border-radius:16px;padding:16px 20px}
.ptitle{font-size:15px;font-weight:600;color:var(--ink);margin:0 0 11px}
.brow{display:grid;grid-template-columns:132px 1fr 34px;align-items:center;gap:12px;margin:8px 0;font-size:13px}
.blbl{white-space:nowrap;overflow:hidden;text-overflow:ellipsis;color:var(--ink)}
.btrack{height:8px;background:var(--subtle);border-radius:99px;overflow:hidden}
.bfill{height:100%;border-radius:99px;transition:width .25s ease}
.bnum{text-align:right;font-weight:600;color:var(--primary)}
.empty{color:var(--muted);padding:16px 0;text-align:center;font-size:13px}
.mhead{display:flex;align-items:center;justify-content:space-between;margin-bottom:8px}
.mhead .ptitle{margin:0}
.mleg{display:flex;gap:18px;font-size:12.5px;color:var(--muted)}
.dot{display:inline-block;width:9px;height:9px;border-radius:50%;margin-right:6px;vertical-align:0}

#graph{flex:1;display:none;position:relative;background:var(--surface);border:1px solid var(--border);border-radius:18px;overflow:hidden}
#gbar{position:absolute;top:12px;left:18px;right:16px;display:flex;flex-wrap:wrap;align-items:center;gap:10px;z-index:3;pointer-events:none}
#glegend{display:flex;flex-wrap:wrap;align-items:center;gap:14px;font-size:12.5px;color:var(--muted);pointer-events:auto;background:rgba(255,254,250,.9);padding:5px 10px;border-radius:10px;border:1px solid var(--border)}
.gctrl{display:flex;align-items:center;gap:6px;margin-left:auto;pointer-events:auto;background:rgba(255,254,250,.92);padding:4px 8px;border-radius:10px;border:1px solid var(--border)}
.gctrl select,.gctrl input{font:12.5px 'Segoe UI',sans-serif;border:1px solid var(--border);border-radius:7px;padding:4px 8px;background:var(--surface);color:var(--ink);outline:none}
.gctrl input{width:140px}
.gbtn{width:30px;height:30px;border-radius:7px;border:1px solid transparent;background:transparent;color:var(--ink);cursor:pointer;display:inline-flex;align-items:center;justify-content:center;font-weight:600}
.gbtn:hover{background:var(--canvas);border-color:var(--border)}
.gbtn svg{width:16px;height:16px}
canvas{width:100%;height:100%;display:block}
#tip{position:absolute;pointer-events:none;background:var(--ink);color:#fff;font-size:12.5px;padding:7px 11px;border-radius:8px;display:none;max-width:310px;z-index:5;box-shadow:0 6px 18px rgba(0,0,0,.15)}
@media (max-width:940px){.cards{grid-template-columns:repeat(2,1fr)}.grid2,.grid3{grid-template-columns:1fr}}
</style>
</head>
<body>
  <div id="stat"></div>
  <div id="graph">
    <div id="gbar">
      <div id="glegend"></div>
      <div class="gctrl">
        <select id="gmode" title="Mode tampilan graf">
          <option value="all">Semua relasi</option>
          <option value="notes">Jaringan catatan</option>
          <option value="library">Relasi pustaka lama</option>
        </select>
        <input id="gsearch" type="text" placeholder="Cari simpul..." />
        <button class="gbtn" id="btnZoomOut" type="button" title="Perkecil">−</button>
        <button class="gbtn" id="btnZoomReset" type="button" title="Reset tampilan">1:1</button>
        <button class="gbtn" id="btnZoomIn" type="button" title="Perbesar">+</button>
        <button class="gbtn" id="btnExpand" type="button" title="Perbesar area Knowledge Graph"></button>
      </div>
    </div>
    <canvas id="cv"></canvas>
    <div id="tip"></div>
  </div>
<script>
const D = __DATA__;
const MN = ['Jan','Feb','Mar','Apr','Mei','Jun','Jul','Agu','Sep','Okt','Nov','Des'];
const COL = {buku:'#214E3C', penulis:'#B85D3B', kategori:'#A67C2E', catatan:'#526B78'};
const SUBCOL = {Ide:'#668775', Referensi:'#B18C59', Cepat:'#AE6963'};
const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const short = (s, n) => { const t = String(s ?? ''); return t.length > (n || 26) ? t.slice(0, (n || 26) - 1) + '…' : t; };

const ICONS = {
  books: '<svg viewBox="0 0 24 24" fill="none" stroke="#214E3C" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><rect x="4" y="4.5" width="4" height="15" rx="1"/><rect x="9.5" y="4.5" width="4" height="15" rx="1"/><path d="M15 5.2l3.6-.8 2 14.4-3.6.8z"/></svg>',
  reading: '<svg viewBox="0 0 24 24" fill="none" stroke="#B85D3B" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M12 6.2C9.5 5 4 5.3 4 5.3v13s5.5-.3 8 1c2.5-1.3 8-1 8-1v-13s-5.5-.3-8 1z"/><line x1="12" y1="6.2" x2="12" y2="19.3"/></svg>',
  done: '<svg viewBox="0 0 24 24" fill="none" stroke="#214E3C" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="8.5"/><path d="M8.5 12.3l2.4 2.5 4.8-5"/></svg>',
  note: '<svg viewBox="0 0 24 24" fill="none" stroke="#526B78" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M13 4H6v16h12v-7.5"/><line x1="4.2" y1="8" x2="6.5" y2="8"/><line x1="4.2" y1="12" x2="6.5" y2="12"/><line x1="4.2" y1="16" x2="6.5" y2="16"/><path d="M17.5 3.8l2.7 2.7-7 7-3 .3.3-3z"/></svg>',
  expand: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M4.5 9V4.5H9M15 4.5h4.5V9M19.5 15v4.5H15M9 19.5H4.5V15"/></svg>',
  collapse: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M4.5 9H9V4.5M15 4.5V9h4.5M19.5 15H15v4.5M9 19.5V15H4.5"/></svg>'
};

/* ---------- 1. Statistik Pustaka & Pengetahuan (CR-022 / D3) ---------- */
function bars(rows, defaultColor) {
  if (!rows.length) return '<div class="empty">Belum ada data tercatat pada periode ini (0).</div>';
  const max = Math.max(1, ...rows.map(r => r.v));
  return rows.map(r => {
    const w = r.v > 0 ? Math.max(3, r.v / max * 100) : 0;
    const col = r.c || defaultColor;
    return '<div class="brow"><div class="blbl" title="' + esc(r.l) + '">' + esc(r.l) + '</div>' +
      '<div class="btrack"><div class="bfill" style="width:' + w + '%;background:' + col + '"></div></div>' +
      '<div class="bnum">' + r.v + '</div></div>';
  }).join('');
}

function buildTwelveMonths(perBulan, periode) {
  const map = new Map();
  (perBulan || []).forEach(r => map.set(r.bulan, {ditambah: r.ditambah || 0, selesai: r.selesai || 0}));
  const slots = [];
  const pLower = String(periode || '').toLowerCase();

  if (pLower.indexOf('tahun') >= 0) {
    for (let m = 1; m <= 12; m++) {
      const key = D.nowYear + '-' + String(m).padStart(2, '0');
      const val = map.get(key) || {ditambah: 0, selesai: 0};
      slots.push({key: key, label: MN[m - 1], ditambah: val.ditambah, selesai: val.selesai});
    }
  } else {
    let y = D.nowYear, m = D.nowMonth;
    const tmp = [];
    for (let i = 0; i < 12; i++) {
      const key = y + '-' + String(m).padStart(2, '0');
      const val = map.get(key) || {ditambah: 0, selesai: 0};
      const lbl = (y === D.nowYear) ? MN[m - 1] : (MN[m - 1] + " '" + String(y).slice(2));
      tmp.push({key: key, label: lbl, ditambah: val.ditambah, selesai: val.selesai});
      m--;
      if (m < 1) { m = 12; y--; }
    }
    tmp.reverse().forEach(x => slots.push(x));
  }
  return slots;
}

function monthChart(perBulan, periode) {
  const rows = buildTwelveMonths(perBulan, periode);
  const maxVal = Math.max(1, ...rows.map(r => Math.max(r.ditambah, r.selesai)));
  const H = 86, top = 18, pad = 22, grp = 82, bw = 18, gap = 6;
  const W = pad * 2 + rows.length * grp;

  let s = '<svg viewBox="0 0 ' + W + ' ' + (H + top + 26) + '" style="width:100%;height:auto;max-height:126px;display:block">';
  s += '<line x1="' + pad + '" x2="' + (W - pad) + '" y1="' + (top + H) + '" y2="' + (top + H) + '" stroke="#DFE4D9" stroke-width="1"/>';

  rows.forEach((r, i) => {
    const cx = pad + i * grp + grp / 2;
    const xLeft = cx - bw - gap / 2;
    const xRight = cx + gap / 2;
    [[r.ditambah, '#526B78', xLeft], [r.selesai, '#214E3C', xRight]].forEach(item => {
      const v = item[0], col = item[1], bx = item[2];
      if (v > 0) {
        const h = Math.max(5, v / maxVal * H);
        s += '<rect x="' + bx + '" y="' + (top + H - h) + '" width="' + bw + '" height="' + h + '" rx="4" fill="' + col + '"/>';
        s += '<text x="' + (bx + bw / 2) + '" y="' + (top + H - h - 5) + '" text-anchor="middle" font-size="11.5" font-weight="600" fill="#68746A">' + v + '</text>';
      } else {
        s += '<text x="' + (bx + bw / 2) + '" y="' + (top + H - 4) + '" text-anchor="middle" font-size="10" fill="#B5BBB4">0</text>';
      }
    });
    s += '<text x="' + cx + '" y="' + (top + H + 19) + '" text-anchor="middle" font-size="11.5" fill="#68746A">' + esc(r.label) + '</text>';
  });

  s += '</svg>';
  return s;
}

function renderStat() {
  const s = D.stats;
  const st = [
    {l:'Belum Dibaca', v:s.belum, c:'#68746A'},
    {l:'Sedang Dibaca', v:s.sedang, c:'#B85D3B'},
    {l:'Selesai', v:s.selesai, c:'#214E3C'},
    {l:'Referensi', v:s.referensi, c:'#526B78'}
  ];
  const kat = (s.perKategori || []).slice(0, 6).map(k => ({l:k.label, v:k.jumlah}));
  const kompCatatan = [
    {l:'Ide permanen', v:s.totalIde || 0, c:'#668775'},
    {l:'Referensi bacaan', v:s.totalReferensiCatatan || 0, c:'#B18C59'},
    {l:'Cepat (Kotak Masuk)', v:s.totalCepat || 0, c:'#AE6963'},
    {l:'Tautan berarah unik', v:s.tautanBerarahUnik || 0, c:'#214E3C'}
  ];

  const subCatatan = (s.totalCatatanSemuaWaktu !== undefined && s.totalCatatanSemuaWaktu !== s.catatan)
    ? (s.catatan + ' baru periode ini · ' + s.totalCatatanSemuaWaktu + ' total')
    : ((s.tautanBerarahUnik || 0) + ' tautan berarah unik');

  document.getElementById('stat').innerHTML =
    '<div class="cards">' +
      '<div class="mcard"><div class="mbadge" style="background:var(--primary-soft)">' + ICONS.books + '</div><div><div class="mlbl">Total buku</div><div class="mval">' + s.total + '</div></div></div>' +
      '<div class="mcard"><div class="mbadge" style="background:var(--accent-soft)">' + ICONS.reading + '</div><div><div class="mlbl">Sedang dibaca</div><div class="mval">' + s.sedang + '</div></div></div>' +
      '<div class="mcard"><div class="mbadge" style="background:var(--primary-soft)">' + ICONS.done + '</div><div><div class="mlbl">Buku selesai</div><div class="mval">' + s.selesai + '</div></div></div>' +
      '<div class="mcard"><div class="mbadge" style="background:var(--slate-soft)">' + ICONS.note + '</div><div><div class="mlbl">Catatan</div><div class="mval">' + (s.totalCatatanSemuaWaktu ?? s.catatan) + '</div><div class="msub">' + esc(subCatatan) + '</div></div></div>' +
    '</div>' +
    '<div class="grid3">' +
      '<div class="panel"><h3 class="ptitle">Status bacaan</h3>' + bars(st, '#214E3C') + '</div>' +
      '<div class="panel"><h3 class="ptitle">Buku per kategori</h3>' + bars(kat, '#214E3C') + '</div>' +
      '<div class="panel"><h3 class="ptitle">Pengetahuan & tautan</h3>' + bars(kompCatatan, '#214E3C') +
        '<div style="font-size:11.5px;color:var(--muted);margin-top:8px">Periode aktif: +' + (s.idePeriode||0) + ' ide · +' + (s.referensiCatatanPeriode||0) + ' referensi · ' + (s.tautanBerarahPeriode||0) + ' tautan terlibat</div></div>' +
    '</div>' +
    '<div class="panel">' +
      '<div class="mhead"><h3 class="ptitle">Aktivitas membaca per bulan</h3>' +
      '<div class="mleg"><span><i class="dot" style="background:#526B78"></i>Ditambahkan</span><span><i class="dot" style="background:#214E3C"></i>Selesai</span></div></div>' +
      monthChart(s.perBulan, D.periode) +
    '</div>';
}

/* ---------- 2. Knowledge Graph Berarah & Interaktif ---------- */
const cv = document.getElementById('cv'), ctx = cv.getContext('2d'), tip = document.getElementById('tip');
const gbox = document.getElementById('graph'), btnExpand = document.getElementById('btnExpand');
let W = 800, H = 520, nodes = [], edges = [], hover = null, drag = null, running = false, heat = 1, expanded = false;
let showNoteCorr = true, graphMode = 'all', searchTerm = '';
let camX = 0, camY = 0, camZoom = 1, panning = false, panStartX = 0, panStartY = 0, pointerDownPos = null;

function postHost(msg) {
  try { if (window.chrome && window.chrome.webview) window.chrome.webview.postMessage(msg); } catch (_) {}
}

function updateExpandButton() {
  btnExpand.innerHTML = expanded ? ICONS.collapse : ICONS.expand;
  btnExpand.title = expanded ? 'Kembalikan ukuran normal (Esc)' : 'Perbesar area Knowledge Graph';
}
btnExpand.addEventListener('click', () => postHost('toggle-expand'));
window.addEventListener('keydown', e => { if (e.key === 'Escape' && expanded) postHost('collapse'); });
window.setExpandedState = function(v) { expanded = !!v; updateExpandButton(); setTimeout(resizeCanvas, 30); };
updateExpandButton();

document.getElementById('gmode').addEventListener('change', e => { graphMode = e.target.value; initGraph(); });
document.getElementById('gsearch').addEventListener('input', e => { searchTerm = e.target.value.trim().toLowerCase(); drawGraph(); });
document.getElementById('btnZoomIn').addEventListener('click', () => { camZoom = Math.min(2.8, camZoom * 1.2); drawGraph(); });
document.getElementById('btnZoomOut').addEventListener('click', () => { camZoom = Math.max(0.4, camZoom / 1.2); drawGraph(); });
document.getElementById('btnZoomReset').addEventListener('click', () => { camZoom = 1; camX = 0; camY = 0; drawGraph(); });

function nodeColor(n) {
  if (n.tipe === 'catatan' && n.subTipe && SUBCOL[n.subTipe]) return SUBCOL[n.subTipe];
  return COL[n.tipe] || '#214E3C';
}

function buildGraphLegend(directedNoteEdgesCount) {
  let html =
    '<span><i class="dot" style="background:#214E3C"></i>Buku</span>' +
    '<span><i class="dot" style="background:#B85D3B"></i>Penulis</span>' +
    '<span><i class="dot" style="background:#A67C2E"></i>Kategori</span>' +
    '<span><i class="dot" style="background:#668775"></i>Ide</span>' +
    '<span><i class="dot" style="background:#B18C59"></i>Referensi</span>' +
    '<span><i class="dot" style="background:#AE6963"></i>Cepat</span>';

  if (directedNoteEdgesCount > 0 && graphMode !== 'library') {
    html += '<label style="display:inline-flex;align-items:center;gap:5px;cursor:pointer;color:var(--ink)">' +
      '<input type="checkbox" id="chkCorr" ' + (showNoteCorr ? 'checked' : '') + ' style="accent-color:#214E3C">Tautan berarah (' + directedNoteEdgesCount + ')</label>';
  }
  document.getElementById('glegend').innerHTML = html;
  const chk = document.getElementById('chkCorr');
  if (chk) chk.addEventListener('change', e => { showNoteCorr = e.target.checked; heat = Math.max(heat, 0.35); startLoop(); });
}

function resizeCanvas() {
  const dpr = window.devicePixelRatio || 1;
  const prevW = W, prevH = H;
  W = gbox.clientWidth || 800;
  H = gbox.clientHeight || 520;
  cv.width = W * dpr;
  cv.height = H * dpr;
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  if (nodes.length && prevW > 0 && prevH > 0 && (prevW !== W || prevH !== H)) {
    const sx = W / prevW, sy = H / prevH;
    nodes.forEach(n => { n.x *= sx; n.y *= sy; });
    heat = Math.max(heat, 0.35);
    startLoop();
  } else {
    drawGraph();
  }
}

function initGraph() {
  resizeCanvas();
  camX = 0; camY = 0; camZoom = 1;
  const rawNodes = (D.graph && D.graph.nodes) || [];
  const rawEdges = (D.graph && D.graph.edges) || [];

  const filteredNodes = rawNodes.filter(n => {
    if (graphMode === 'notes') return n.tipe === 'catatan';
    if (graphMode === 'library') return !(n.tipe === 'catatan' && n.standalone);
    return true;
  });

  const byId = new Map();
  nodes = filteredNodes.map((n, i) => {
    const a = (i / Math.max(1, filteredNodes.length)) * Math.PI * 2;
    const rad = Math.min(W, H) * 0.27;
    const r = n.tipe === 'buku' ? 20 : n.tipe === 'kategori' ? 17 : n.tipe === 'catatan' ? 15 : 13;
    const o = {
      id: n.id, label: n.label, tipe: n.tipe, entityId: n.entityId,
      subTipe: n.subTipe || '', standalone: !!n.standalone, r: r,
      x: W / 2 + Math.cos(a) * rad + ((i * 37) % 19 - 9),
      y: H / 2 + Math.sin(a) * rad + ((i * 53) % 19 - 9),
      vx: 0, vy: 0
    };
    byId.set(n.id, o);
    return o;
  });

  const pairLookup = new Set(rawEdges.filter(e => e.directed).map(e => e.s + '>' + e.t));
  let directedCount = 0;
  edges = rawEdges.map(e => {
    const a = byId.get(e.s), b = byId.get(e.t);
    if (!a || !b) return null;
    const isNoteCorr = !!e.directed || (a.tipe === 'catatan' && b.tipe === 'catatan');
    if (graphMode === 'library' && isNoteCorr) return null;
    if (isNoteCorr) directedCount++;
    const bidirectional = isNoteCorr && pairLookup.has(e.t + '>' + e.s);
    return {a: a, b: b, corr: isNoteCorr, directed: isNoteCorr, bi: bidirectional};
  }).filter(Boolean);

  buildGraphLegend(directedCount);
  heat = 1;
  startLoop();
}

function stepPhysics() {
  const activeEdges = showNoteCorr ? edges : edges.filter(e => !e.corr);
  for (let i = 0; i < nodes.length; i++) {
    for (let j = i + 1; j < nodes.length; j++) {
      const a = nodes[i], b = nodes[j];
      let dx = b.x - a.x, dy = b.y - a.y;
      let d2 = dx * dx + dy * dy + 1;
      let f = 2700 / d2, d = Math.sqrt(d2);
      a.vx -= dx / d * f; a.vy -= dy / d * f;
      b.vx += dx / d * f; b.vy += dy / d * f;
    }
  }
  activeEdges.forEach(e => {
    let dx = e.b.x - e.a.x, dy = e.b.y - e.a.y;
    let d = Math.sqrt(dx * dx + dy * dy) || 1;
    let ideal = e.corr ? 115 : 95;
    let f = (d - ideal) * (e.corr ? 0.025 : 0.036);
    e.a.vx += dx / d * f; e.a.vy += dy / d * f;
    e.b.vx -= dx / d * f; e.b.vy -= dy / d * f;
  });
  const topSafe = 66;
  nodes.forEach(n => {
    if (n === drag) { n.vx = n.vy = 0; return; }
    n.vx += (W / 2 - n.x) * 0.0045;
    n.vy += ((H + topSafe / 2) / 2 - n.y) * 0.0045;
    n.vx *= 0.80; n.vy *= 0.80;
    n.x += n.vx * heat; n.y += n.vy * heat;
  });
  heat *= 0.986;
}

function drawArrowhead(tx, ty, angle, color) {
  const len = 8.5, wing = 0.46;
  ctx.save();
  ctx.fillStyle = color;
  ctx.beginPath();
  ctx.moveTo(tx, ty);
  ctx.lineTo(tx - len * Math.cos(angle - wing), ty - len * Math.sin(angle - wing));
  ctx.lineTo(tx - len * Math.cos(angle + wing), ty - len * Math.sin(angle + wing));
  ctx.closePath();
  ctx.fill();
  ctx.restore();
}

function drawNodeGlyph(n) {
  ctx.save();
  ctx.strokeStyle = '#FFFEFA';
  ctx.lineWidth = 1.5;
  ctx.lineCap = 'round';
  ctx.lineJoin = 'round';
  const x = n.x, y = n.y;
  if (n.tipe === 'buku') {
    ctx.strokeRect(x - 4.5, y - 5.5, 9, 11);
    ctx.beginPath(); ctx.moveTo(x - 1.8, y - 5.5); ctx.lineTo(x - 1.8, y + 5.5); ctx.stroke();
  } else if (n.tipe === 'penulis') {
    ctx.beginPath(); ctx.arc(x, y - 2.3, 2.3, 0, Math.PI * 2); ctx.stroke();
    ctx.beginPath(); ctx.arc(x, y + 5.2, 4.3, Math.PI * 1.12, Math.PI * 1.88); ctx.stroke();
  } else if (n.tipe === 'kategori') {
    ctx.beginPath();
    ctx.moveTo(x - 4.5, y - 4.5); ctx.lineTo(x + 0.8, y - 4.5); ctx.lineTo(x + 5, y - 0.3);
    ctx.lineTo(x - 0.3, y + 5); ctx.lineTo(x - 4.5, y + 0.8); ctx.closePath(); ctx.stroke();
  } else {
    ctx.strokeRect(x - 4, y - 5, 8, 10);
    ctx.beginPath();
    ctx.moveTo(x - 2, y - 1.6); ctx.lineTo(x + 2, y - 1.6);
    ctx.moveTo(x - 2, y + 1.6); ctx.lineTo(x + 2, y + 1.6);
    ctx.stroke();
  }
  ctx.restore();
}

function screenToWorld(sx, sy) {
  return {
    x: (sx - W / 2 - camX) / camZoom + W / 2,
    y: (sy - H / 2 - camY) / camZoom + H / 2
  };
}

function drawGraph() {
  ctx.clearRect(0, 0, W, H);
  if (!nodes.length) {
    ctx.fillStyle = '#68746A';
    ctx.font = '14px "Segoe UI", sans-serif';
    ctx.textAlign = 'center';
    ctx.fillText('Belum ada simpul untuk ditampilkan pada mode ini.', W / 2, H / 2);
    return;
  }

  ctx.save();
  ctx.translate(W / 2 + camX, H / 2 + camY);
  ctx.scale(camZoom, camZoom);
  ctx.translate(-W / 2, -H / 2);

  const visibleEdges = (showNoteCorr || graphMode === 'notes') ? edges : edges.filter(e => !e.corr);
  const rel = new Set();
  if (hover) {
    rel.add(hover.id);
    visibleEdges.forEach(e => {
      if (e.a === hover) rel.add(e.b.id);
      if (e.b === hover) rel.add(e.a.id);
    });
  }

  visibleEdges.forEach(e => {
    const hi = hover && (e.a === hover || e.b === hover);
    ctx.save();
    const edgeColor = e.corr
      ? (hi ? '#214E3C' : (hover ? 'rgba(33,78,60,.16)' : 'rgba(33,78,60,.58)'))
      : (hi ? '#214E3C' : (hover ? 'rgba(205,210,200,.35)' : '#CFD4C8'));
    ctx.strokeStyle = edgeColor;
    ctx.lineWidth = hi ? 2.1 : (e.corr ? 1.65 : 1.15);
    if (e.corr) ctx.setLineDash([5, 4]);

    const dx = e.b.x - e.a.x, dy = e.b.y - e.a.y;
    const dist = Math.hypot(dx, dy) || 1;
    const ux = dx / dist, uy = dy / dist;

    if (e.bi) {
      // Dua arah eksplisit (A -> B dan B -> A): lengkungkan sedikit ke sisi kanan arah masing-masing agar kedua panah tampak jelas
      const nx = -uy * 14, ny = ux * 14;
      const mx = (e.a.x + e.b.x) / 2 + nx, my = (e.a.y + e.b.y) / 2 + ny;
      const endAngle = Math.atan2(e.b.y - my, e.b.x - mx);
      const tx = e.b.x - Math.cos(endAngle) * (e.b.r + 3);
      const ty = e.b.y - Math.sin(endAngle) * (e.b.r + 3);
      ctx.beginPath();
      ctx.moveTo(e.a.x, e.a.y);
      ctx.quadraticCurveTo(mx, my, tx, ty);
      ctx.stroke();
      ctx.setLineDash([]);
      if (e.directed) drawArrowhead(tx, ty, endAngle, edgeColor);
    } else {
      const tx = e.b.x - ux * (e.b.r + 3);
      const ty = e.b.y - uy * (e.b.r + 3);
      ctx.beginPath();
      ctx.moveTo(e.a.x, e.a.y);
      ctx.lineTo(tx, ty);
      ctx.stroke();
      ctx.setLineDash([]);
      if (e.directed) drawArrowhead(tx, ty, Math.atan2(dy, dx), edgeColor);
    }
    ctx.restore();
  });

  nodes.forEach(n => {
    const matchSearch = searchTerm.length > 0 && n.label.toLowerCase().includes(searchTerm);
    const dim = (hover && !rel.has(n.id)) || (searchTerm.length > 0 && !matchSearch);
    ctx.globalAlpha = dim ? 0.24 : 1;

    const col = nodeColor(n);
    ctx.beginPath();
    ctx.arc(n.x, n.y, n.r + (matchSearch ? 8 : 5), 0, Math.PI * 2);
    ctx.fillStyle = matchSearch ? 'rgba(33,78,60,.24)' : 'rgba(33,78,60,.11)';
    ctx.fill();

    ctx.beginPath();
    ctx.arc(n.x, n.y, n.r, 0, Math.PI * 2);
    ctx.fillStyle = col;
    ctx.fill();
    ctx.lineWidth = (hover === n || matchSearch) ? 2.6 : 1.5;
    ctx.strokeStyle = '#FFFEFA';
    ctx.stroke();

    drawNodeGlyph(n);

    ctx.fillStyle = '#252C26';
    ctx.font = (n.tipe === 'buku' ? '600 ' : '') + '12px "Segoe UI", sans-serif';
    ctx.textAlign = 'center';
    ctx.fillText(short(n.label, 25), n.x, n.y + n.r + 17);
  });
  ctx.globalAlpha = 1;
  ctx.restore();
}

function startLoop() {
  if (running) return;
  running = true;
  (function frame() {
    if (document.getElementById('graph').style.display === 'none') { running = false; return; }
    stepPhysics();
    drawGraph();
    if (heat > 0.03 || drag) requestAnimationFrame(frame);
    else running = false;
  })();
}

function hitNode(sx, sy) {
  const w = screenToWorld(sx, sy);
  for (let i = nodes.length - 1; i >= 0; i--) {
    const n = nodes[i];
    if ((n.x - w.x) ** 2 + (n.y - w.y) ** 2 <= (n.r + 5) ** 2) return n;
  }
  return null;
}

cv.addEventListener('wheel', e => {
  e.preventDefault();
  const factor = e.deltaY < 0 ? 1.12 : 0.89;
  camZoom = Math.min(2.8, Math.max(0.4, camZoom * factor));
  drawGraph();
}, {passive: false});

cv.addEventListener('mousemove', e => {
  const r = cv.getBoundingClientRect();
  const mx = e.clientX - r.left, my = e.clientY - r.top;
  if (drag) {
    const w = screenToWorld(mx, my);
    drag.x = w.x; drag.y = w.y;
    heat = Math.max(heat, 0.25);
    startLoop();
    return;
  }
  if (panning) {
    camX += mx - panStartX;
    camY += my - panStartY;
    panStartX = mx;
    panStartY = my;
    drawGraph();
    return;
  }
  const h = hitNode(mx, my);
  if (h !== hover) { hover = h; drawGraph(); }
  if (h) {
    cv.style.cursor = (h.entityId ? 'pointer' : 'grab');
    tip.style.display = 'block';
    const kindLbl = h.tipe === 'catatan'
      ? ('Catatan ' + (h.subTipe || '') + (h.standalone ? ' · Mandiri' : '') + ' (klik untuk buka)')
      : (h.tipe === 'buku' ? 'Buku (klik untuk detail)' : h.tipe);
    tip.textContent = kindLbl + '  ·  ' + h.label;
    tip.style.left = Math.min(W - 260, mx + 14) + 'px';
    tip.style.top = Math.max(12, my - 10) + 'px';
  } else {
    cv.style.cursor = 'default';
    tip.style.display = 'none';
  }
});

cv.addEventListener('mousedown', e => {
  const r = cv.getBoundingClientRect();
  const mx = e.clientX - r.left, my = e.clientY - r.top;
  pointerDownPos = {x: mx, y: my};
  const h = hitNode(mx, my);
  if (h) {
    drag = h;
    heat = Math.max(heat, 0.3);
    startLoop();
  } else {
    panning = true;
    panStartX = mx;
    panStartY = my;
  }
});

window.addEventListener('mouseup', e => {
  if (pointerDownPos && drag) {
    const r = cv.getBoundingClientRect();
    const mx = e.clientX - r.left, my = e.clientY - r.top;
    const moved = Math.hypot(mx - pointerDownPos.x, my - pointerDownPos.y);
    if (moved < 5 && drag.entityId) {
      if (drag.tipe === 'catatan') postHost('open-note:' + drag.entityId);
      else if (drag.tipe === 'buku') postHost('open-book:' + drag.entityId);
    }
  }
  drag = null;
  panning = false;
  pointerDownPos = null;
});
cv.addEventListener('mouseleave', () => { hover = null; tip.style.display = 'none'; drawGraph(); });
window.addEventListener('resize', resizeCanvas);

window.setSecarikView = function(v) {
  const isGraph = v === 'graph';
  document.getElementById('stat').style.display = isGraph ? 'none' : 'block';
  document.getElementById('graph').style.display = isGraph ? 'block' : 'none';
  if (isGraph) initGraph();
  postHost(v);
};

renderStat();
if (D.view === 'graph') window.setSecarikView('graph');
</script>
</body>
</html>
""";
    }
}
