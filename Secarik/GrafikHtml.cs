// ============================================================================
// FILE        : GrafikHtml.cs
// PERAN       : Generator halaman HTML/CSS/SVG/Canvas 100% offline (tanpa CDN)
//               untuk Tab Statistik & Knowledge Graph di dalam WebView2.
// DAFTAR ISI  :
//   1. Build() (C#)        : Serialisasi StatistikData & GraphData ke JSON camelCase
//                            + sanitasi anti script-breakout ("</" -> "<\/")
//   2. Template CSS        : Replikasi token warna Warm Paper dari Theme.cs
//   3. JS Modul Statistik  : bars() (horizontal bar), monthChart() (SVG 12 bulan), renderStat()
//   4. JS Knowledge Graph  : buildGraph(), step() (fisika Coulomb + Hooke + centering),
//                            draw() (Canvas High-DPI), pick() (hit-testing), drag & hover
//   5. JS Navigasi Tab     : show() + kirim tab aktif ke C# lewat window.chrome.webview.postMessage
// TERKAIT     : Models.cs, Theme.cs, UC_Grafik.cs
// ============================================================================

using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace AppPerpustakaan
{
    /// <summary>
    /// Menghasilkan halaman HTML (tanpa CDN / offline) berisi statistik koleksi dan Knowledge Graph interaktif.
    /// </summary>
    public static class GrafikHtml
    {
        // ==================== 1. BUILDER HTML & SERIALISASI JSON (C# -> JS) ====================

        /// <summary>
        /// Menyisipkan data statistik, graf, label periode, dan tab aktif ke dalam template HTML.
        /// Menggunakan CamelCasePropertyNamesContractResolver agar properti C# otomatis menjadi camelCase di JS.
        /// </summary>
        public static string Build(StatistikData stats, GraphData graph, string periode, string view)
        {
            var settings = new JsonSerializerSettings { ContractResolver = new CamelCasePropertyNamesContractResolver() };
            // Sanitasi "</" mencegah data teks memutus tag </script> secara tidak sengaja (anti-XSS)
            string json = JsonConvert.SerializeObject(new { stats, graph, periode, view }, settings)
                .Replace("</", "<\\/");
            return Template.Replace("__DATA__", json);
        }

        // ==================== 2. TEMPLATE HTML / CSS / JAVASCRIPT OFFLINE ====================

        private const string Template = """
<!DOCTYPE html>
<html lang="id">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>
/* Token warna selaras dengan Secarik/Theme.cs (Warm Paper & British Library) */
:root{--canvas:#FBF9F5;--sidebar:#F2EFE9;--border:#E4DFD5;--ink:#23201D;--muted:#6E675F;--primary:#1E4D3B;--accent:#B85D3B}
*{box-sizing:border-box}
html,body{margin:0;height:100%;background:#fff;color:var(--ink);font-family:'Segoe UI',system-ui,sans-serif;font-size:14px}
body{display:flex;flex-direction:column}
header{display:flex;align-items:center;gap:14px;padding:12px 16px;border-bottom:1px solid var(--border);background:#fff}
.seg{display:inline-flex;border:1px solid var(--border);border-radius:8px;overflow:hidden}
.seg button{border:0;background:#fff;padding:7px 18px;font:inherit;font-weight:600;color:var(--muted);cursor:pointer}
.seg button.on{background:var(--primary);color:#fff}
.meta{margin-left:auto;color:var(--muted);font-size:12px}
main{flex:1;min-height:0;position:relative}
#stat{position:absolute;inset:0;overflow:auto;padding:18px;background:#fff}
#graph{position:absolute;inset:0;display:none;background:var(--canvas)}
canvas{width:100%;height:100%;display:block}
.cards{display:grid;grid-template-columns:repeat(4,1fr);gap:12px;margin-bottom:14px}
.card{border:1px solid var(--border);border-radius:10px;padding:14px 16px;background:#fff}
.card .t{font-size:11px;font-weight:700;letter-spacing:.05em;color:var(--muted);text-transform:uppercase}
.card .v{font-family:Georgia,serif;font-size:30px;font-weight:700;margin-top:4px}
.grid2{display:grid;grid-template-columns:1fr 1fr;gap:12px;margin-bottom:14px}
h3{font-family:Georgia,serif;font-size:15px;color:var(--primary);margin:0 0 12px}
.row{display:grid;grid-template-columns:130px 1fr 34px;align-items:center;gap:10px;margin:9px 0;font-size:13px}
.row .lbl{white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.track{height:10px;background:var(--sidebar);border-radius:6px;overflow:hidden}
.fill{height:100%;border-radius:6px}
.num{text-align:right;font-family:Consolas,monospace;color:var(--muted)}
.empty{color:var(--muted);padding:18px 0;text-align:center}
.legend{display:flex;gap:16px;font-size:12px;color:var(--muted);margin-bottom:6px}
.legend i,#glegend i{display:inline-block;width:10px;height:10px;border-radius:3px;margin-right:6px;vertical-align:-1px}
#glegend{position:absolute;left:14px;bottom:12px;display:flex;gap:14px;background:rgba(255,255,255,.94);border:1px solid var(--border);border-radius:8px;padding:6px 12px;font-size:12px;color:var(--muted)}
#ghint{position:absolute;right:14px;bottom:12px;font-size:12px;color:var(--muted)}
#tip{position:absolute;pointer-events:none;background:var(--ink);color:#fff;font-size:12px;padding:5px 9px;border-radius:6px;display:none;max-width:300px}
@media (max-width:760px){.cards{grid-template-columns:repeat(2,1fr)}.grid2{grid-template-columns:1fr}}
</style>
</head>
<body>
<header>
  <div class="seg"><button id="bStat" class="on">Statistik</button><button id="bGraph">Knowledge Graph</button></div>
  <div class="meta" id="meta"></div>
</header>
<main>
  <div id="stat"></div>
  <div id="graph"><canvas id="cv"></canvas><div id="glegend"></div><div id="ghint">Seret simpul untuk menggeser · arahkan kursor untuk melihat relasi</div><div id="tip"></div></div>
</main>
<script>
// Payload JSON yang disuntikkan dari C# (GrafikHtml.Build)
const D = __DATA__;
const MN = ['Jan','Feb','Mar','Apr','Mei','Jun','Jul','Agu','Sep','Okt','Nov','Des'];
const COL = {buku:'#1E4D3B', penulis:'#B85D3B', kategori:'#B58B2A', catatan:'#5F7A8A'};
const NAMA = {buku:'Buku', penulis:'Penulis', kategori:'Kategori', catatan:'Catatan'};
// Escape karakter HTML sebelum masuk innerHTML (anti-XSS)
const esc = s => String(s).replace(/[&<>"']/g, c => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const short = (s, n) => s.length > (n || 26) ? s.slice(0, (n || 26) - 1) + '…' : s;
document.getElementById('meta').textContent = 'Periode statistik: ' + D.periode;

/* ---------- 1. Modul Statistik (DOM & SVG) ---------- */

// Merender daftar bar horizontal untuk distribusi status baca dan kategori
function bars(rows, color) {
  if (!rows.length) return '<div class="empty">Belum ada data.</div>';
  const max = Math.max(1, ...rows.map(r => r.v));
  return rows.map(r => '<div class="row"><div class="lbl" title="' + esc(r.l) + '">' + esc(r.l) + '</div>' +
    '<div class="track"><div class="fill" style="width:' + (r.v / max * 100) + '%;background:' + (r.c || color) + '"></div></div>' +
    '<div class="num">' + r.v + '</div></div>').join('');
}

// Merender diagram batang SVG perbandingan buku ditambahkan vs. selesai per bulan
function monthChart(rows) {
  if (!rows.length) return '<div class="empty">Belum ada aktivitas pada periode ini.</div>';
  const max = Math.max(1, ...rows.map(r => Math.max(r.ditambah, r.selesai)));
  const bw = 22, gap = 4, grp = bw * 2 + gap + 22, H = 170, top = 18, pad = 16;
  const W = pad * 2 + rows.length * grp;
  let s = '<svg viewBox="0 0 ' + W + ' ' + (H + top + 26) + '" style="width:100%;max-width:' + Math.max(420, W * 1.5) + 'px;display:block;margin:0 auto">';
  s += '<line x1="0" x2="' + W + '" y1="' + (top + H) + '" y2="' + (top + H) + '" stroke="#E4DFD5"/>';
  rows.forEach((r, i) => {
    const x = pad + i * grp, p = r.bulan.split('-');
    const lbl = MN[parseInt(p[1], 10) - 1] + " '" + p[0].slice(2);
    [[r.ditambah, '#1E4D3B', x], [r.selesai, '#B85D3B', x + bw + gap]].forEach(a => {
      const v = a[0], c = a[1], bx = a[2], h = v / max * H;
      s += '<rect x="' + bx + '" y="' + (top + H - h) + '" width="' + bw + '" height="' + h + '" rx="3" fill="' + c + '"/>';
      if (v > 0) s += '<text x="' + (bx + bw / 2) + '" y="' + (top + H - h - 5) + '" text-anchor="middle" font-size="11" fill="#6E675F">' + v + '</text>';
    });
    s += '<text x="' + (x + bw + gap / 2) + '" y="' + (top + H + 17) + '" text-anchor="middle" font-size="11" fill="#6E675F">' + lbl + '</text>';
  });
  return s + '</svg>';
}

// Merakit seluruh konten tab Statistik (4 kartu angka, 2 grafik bar, 1 tren bulanan)
function renderStat() {
  const s = D.stats;
  const st = [
    {l:'Belum Dibaca', v:s.belum, c:'#8C847A'}, {l:'Sedang Dibaca', v:s.sedang, c:'#B85D3B'},
    {l:'Selesai', v:s.selesai, c:'#1E4D3B'}, {l:'Referensi', v:s.referensi, c:'#5F7A8A'}];
  const kat = s.perKategori.slice(0, 8).map(k => ({l:k.label, v:k.jumlah}));
  document.getElementById('stat').innerHTML =
    '<div class="cards">' +
      '<div class="card"><div class="t">Total Buku</div><div class="v">' + s.total + '</div></div>' +
      '<div class="card"><div class="t">Selesai Dibaca</div><div class="v" style="color:var(--primary)">' + s.selesai + '</div></div>' +
      '<div class="card"><div class="t">Sedang Dibaca</div><div class="v" style="color:var(--accent)">' + s.sedang + '</div></div>' +
      '<div class="card"><div class="t">Catatan Riset</div><div class="v" style="color:#5F7A8A">' + s.catatan + '</div></div>' +
    '</div>' +
    '<div class="grid2">' +
      '<div class="card"><h3>Status Bacaan</h3>' + bars(st, '#1E4D3B') + '</div>' +
      '<div class="card"><h3>Buku per Kategori</h3>' + bars(kat, '#1E4D3B') + '</div>' +
    '</div>' +
    '<div class="card"><h3>Aktivitas per Bulan</h3>' +
      '<div class="legend"><span><i style="background:#1E4D3B"></i>Buku ditambahkan</span><span><i style="background:#B85D3B"></i>Buku selesai</span></div>' +
      monthChart(s.perBulan) + '</div>';
}

/* ---------- 2. Modul Knowledge Graph (Force-Directed Canvas 2D) ---------- */

const cv = document.getElementById('cv'), ctx = cv.getContext('2d'), tip = document.getElementById('tip');
const gbox = document.getElementById('graph');
let W = 0, H = 0, dpr = 1, nodes = [], edges = [], hover = null, drag = null;
// alpha = suhu simulated annealing; running & dirty menghentikan render CPU saat graf sudah tenang
let alpha = 1, running = true, dirty = true, built = false;

// Menyesuaikan resolusi internal Canvas dengan Device Pixel Ratio (High-DPI)
function sizeCanvas() {
  const r = cv.getBoundingClientRect();
  dpr = window.devicePixelRatio || 1;
  W = r.width; H = r.height;
  cv.width = Math.max(1, W * dpr); cv.height = Math.max(1, H * dpr);
  ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
}

// Mengubah data JSON nodes/edges menjadi objek fisika graf + menghitung radius & legenda
function buildGraph() {
  const map = new Map();
  const n = D.graph.nodes.length;
  const R = Math.max(120, Math.sqrt(n) * 40);
  nodes = D.graph.nodes.map((o, i) => {
    const a = i / Math.max(1, n) * Math.PI * 2, rr = R * (0.3 + Math.random() * 0.7);
    const x = {id:o.id, label:o.label, tipe:o.tipe, x:Math.cos(a) * rr, y:Math.sin(a) * rr, vx:0, vy:0, deg:0, nb:new Set()};
    map.set(o.id, x);
    return x;
  });
  edges = [];
  D.graph.edges.forEach(e => {
    const a = map.get(e.s), b = map.get(e.t);
    if (a && b) { edges.push({a:a, b:b}); a.deg++; b.deg++; a.nb.add(b); b.nb.add(a); }
  });
  // Ukuran simpul proporsional terhadap tipe entitas dan jumlah koneksi (degree centrality)
  nodes.forEach(o => { o.r = (o.tipe === 'buku' ? 9 : o.tipe === 'catatan' ? 5 : 7) + Math.min(o.deg, 5); });
  const cnt = {buku:0, penulis:0, kategori:0, catatan:0};
  nodes.forEach(o => { if (cnt[o.tipe] !== undefined) cnt[o.tipe]++; });
  document.getElementById('glegend').innerHTML = Object.keys(COL).map(k =>
    '<span><i style="background:' + COL[k] + '"></i>' + NAMA[k] + ' (' + cnt[k] + ')</span>').join('');
  alpha = 1; running = true; dirty = true;
}

// Satu iterasi simulasi fisika: tolak-menolak Coulomb + pegas Hooke + gravitasi pusat + damping
function step() {
  const n = nodes.length;
  for (let i = 0; i < n; i++) {
    const a = nodes[i];
    for (let j = i + 1; j < n; j++) {
      const b = nodes[j];
      let dx = a.x - b.x, dy = a.y - b.y, d2 = dx * dx + dy * dy;
      if (d2 < 1) { dx = Math.random() - .5; dy = Math.random() - .5; d2 = 1; }
      if (d2 > 160000) continue; // Spatial cutoff (d > 400px) untuk efisiensi komputasi
      const d = Math.sqrt(d2), f = 2600 / d2 * alpha, fx = dx / d * f, fy = dy / d * f;
      a.vx += fx; a.vy += fy; b.vx -= fx; b.vy -= fy;
    }
  }
  edges.forEach(e => {
    const dx = e.b.x - e.a.x, dy = e.b.y - e.a.y, d = Math.sqrt(dx * dx + dy * dy) || 1;
    const f = (d - 95) * 0.02 * alpha, fx = dx / d * f, fy = dy / d * f;
    e.a.vx += fx; e.a.vy += fy; e.b.vx -= fx; e.b.vy -= fy;
  });
  nodes.forEach(o => {
    o.vx -= o.x * 0.01 * alpha; o.vy -= o.y * 0.01 * alpha;
    if (o === drag) return;
    o.vx *= 0.82; o.vy *= 0.82; o.x += o.vx; o.y += o.vy;
  });
}

// Menggambar seluruh edge, simpul, sorotan tetangga saat hover, dan label teks ke Canvas
function draw() {
  ctx.clearRect(0, 0, W, H);
  ctx.fillStyle = '#FBF9F5'; ctx.fillRect(0, 0, W, H);
  if (!nodes.length) {
    ctx.fillStyle = '#6E675F'; ctx.font = '14px Segoe UI, sans-serif'; ctx.textAlign = 'center';
    ctx.fillText('Belum ada data. Tambahkan buku untuk membangun Knowledge Graph.', W / 2, H / 2);
    return;
  }
  ctx.save(); ctx.translate(W / 2, H / 2);
  const hl = hover;
  edges.forEach(e => {
    const on = hl && (e.a === hl || e.b === hl);
    ctx.strokeStyle = on ? '#1E4D3B' : (hl ? 'rgba(205,198,185,.35)' : '#D6CFC1');
    ctx.lineWidth = on ? 1.8 : 1;
    ctx.beginPath(); ctx.moveTo(e.a.x, e.a.y); ctx.lineTo(e.b.x, e.b.y); ctx.stroke();
  });
  nodes.forEach(o => {
    const dim = hl && o !== hl && !hl.nb.has(o);
    ctx.globalAlpha = dim ? 0.25 : 1;
    ctx.beginPath(); ctx.arc(o.x, o.y, o.r, 0, Math.PI * 2);
    ctx.fillStyle = COL[o.tipe] || '#888'; ctx.fill();
    if (o === hl) { ctx.lineWidth = 3; ctx.strokeStyle = '#23201D'; ctx.stroke(); }
    const lab = o.tipe === 'buku' || o === hl || (hl && hl.nb.has(o)) || nodes.length <= 40;
    if (lab) {
      ctx.fillStyle = '#23201D'; ctx.textAlign = 'center';
      ctx.font = (o.tipe === 'buku' ? '600 12px' : '11px') + ' Segoe UI, sans-serif';
      ctx.fillText(short(o.label), o.x, o.y + o.r + 14);
    }
  });
  ctx.globalAlpha = 1; ctx.restore();
}

// Konversi koordinat mouse ke ruang graf berpusat di (0,0) & hit-testing jarak kuadrat
function pos(ev) { const r = cv.getBoundingClientRect(); return {x: ev.clientX - r.left - W / 2, y: ev.clientY - r.top - H / 2}; }
function pick(p) {
  for (let i = nodes.length - 1; i >= 0; i--) {
    const o = nodes[i], dx = o.x - p.x, dy = o.y - p.y;
    if (dx * dx + dy * dy <= (o.r + 4) * (o.r + 4)) return o;
  }
  return null;
}

// Interaksi mouse: hover (sorot relasi & tooltip) serta drag simpul
cv.addEventListener('mousemove', ev => {
  const p = pos(ev);
  if (drag) { drag.x = p.x; drag.y = p.y; drag.vx = 0; drag.vy = 0; alpha = Math.max(alpha, 0.3); running = true; }
  const h = pick(p);
  if (h !== hover) { hover = h; dirty = true; cv.style.cursor = h ? 'pointer' : 'default'; }
  if (h) {
    const gb = gbox.getBoundingClientRect();
    tip.style.display = 'block';
    tip.textContent = NAMA[h.tipe] + ': ' + h.label + '  ·  ' + h.deg + ' koneksi';
    tip.style.left = Math.min(ev.clientX - gb.left + 14, gb.width - 240) + 'px';
    tip.style.top = (ev.clientY - gb.top + 14) + 'px';
  } else tip.style.display = 'none';
});
cv.addEventListener('mousedown', ev => { drag = pick(pos(ev)); if (drag) { alpha = Math.max(alpha, 0.3); running = true; } });
window.addEventListener('mouseup', () => { drag = null; });
cv.addEventListener('mouseleave', () => { hover = null; drag = null; tip.style.display = 'none'; dirty = true; });

// Loop animasi frame-by-frame (berhenti menghitung saat suhu alpha < 0.012 dan tidak sedang drag)
function loop() {
  if (gbox.style.display !== 'none') {
    if (running) {
      step(); alpha *= 0.995; dirty = true;
      if (alpha < 0.012 && !drag) running = false;
    }
    if (dirty) { draw(); dirty = false; }
  }
  requestAnimationFrame(loop);
}

/* ---------- 3. Navigasi Tab & Bridge JS -> C# ---------- */

function show(v) {
  document.getElementById('stat').style.display = v === 'stat' ? 'block' : 'none';
  gbox.style.display = v === 'graph' ? 'block' : 'none';
  document.getElementById('bStat').classList.toggle('on', v === 'stat');
  document.getElementById('bGraph').classList.toggle('on', v === 'graph');
  if (v === 'graph') { if (!built) { buildGraph(); built = true; } sizeCanvas(); dirty = true; }
  // Beri tahu UC_Grafik (C#) tab mana yang sedang aktif agar tersimpan saat ganti periode
  try { window.chrome.webview.postMessage(v); } catch (e) {}
}
document.getElementById('bStat').onclick = () => show('stat');
document.getElementById('bGraph').onclick = () => show('graph');
window.addEventListener('resize', () => { if (gbox.style.display !== 'none') { sizeCanvas(); dirty = true; } });

renderStat();
show(D.view === 'graph' ? 'graph' : 'stat');
requestAnimationFrame(loop);
</script>
</body>
</html>
""";
    }
}
