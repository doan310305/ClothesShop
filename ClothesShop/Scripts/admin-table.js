// Tìm kiếm, lọc (danh mục, trạng thái, ngày) và phân trang bảng ngay trên trình duyệt
function initTable(cfg) {
    var rows = Array.prototype.slice.call(document.querySelectorAll(cfg.rows));
    var pager = document.getElementById(cfg.pager);
    var emptyBox = document.getElementById(cfg.empty);
    var size = cfg.pageSize || 10;
    var state = { q: "", cat: "", status: "", from: "", to: "", page: 1 };

    // Bỏ dấu và chữ hoa để gõ "ao so mi" vẫn tìm ra "Áo sơ mi"
    function norm(s) {
        return (s || "").toLowerCase().replace(/đ/g, "d").normalize("NFD").replace(/[\u0300-\u036f]/g, "");
    }

    function render() {
        var q = norm(state.q.trim());
        var list = rows.filter(function (r) {
            if (q && norm(r.getAttribute("data-q")).indexOf(q) === -1) return false;
            if (state.cat && r.getAttribute("data-cat") !== state.cat) return false;
            if (state.status && r.getAttribute("data-status") !== state.status) return false;
            // Ngày dạng yyyy-MM-dd nên so sánh chữ là so sánh được ngày
            var d = r.getAttribute("data-date") || "";
            if (state.from && d < state.from) return false;
            if (state.to && d > state.to) return false;
            return true;
        });
        var pages = Math.max(1, Math.ceil(list.length / size));
        if (state.page > pages) state.page = pages;

        rows.forEach(function (r) { r.style.display = "none"; });
        list.slice((state.page - 1) * size, state.page * size).forEach(function (r) { r.style.display = ""; });
        if (emptyBox) emptyBox.style.display = list.length === 0 ? "" : "none";
        drawPager(pages);
    }

    function drawPager(pages) {
        if (!pager) return;
        pager.innerHTML = "";
        if (pages <= 1) return;
        function add(text, page, on, off) {
            var el = document.createElement(on || off ? "span" : "a");
            el.innerHTML = text;
            if (on) el.className = "on";
            else if (off) el.className = "off";
            else {
                el.href = "#";
                el.addEventListener("click", function (e) { e.preventDefault(); state.page = page; render(); });
            }
            pager.appendChild(el);
        }
        add("&lsaquo;", state.page - 1, false, state.page === 1);
        for (var i = 1; i <= pages; i++) add(i, i, i === state.page, false);
        add("&rsaquo;", state.page + 1, false, state.page === pages);
    }

    if (cfg.search) {
        document.getElementById(cfg.search).addEventListener("input", function () {
            state.q = this.value; state.page = 1; render();
        });
    }
    if (cfg.cat) {
        document.getElementById(cfg.cat).addEventListener("change", function () {
            state.cat = this.value; state.page = 1; render();
        });
    }
    if (cfg.tabs) {
        var box = document.getElementById(cfg.tabs);
        box.addEventListener("click", function (e) {
            var b = e.target.closest("button");
            if (!b) return;
            box.querySelectorAll("button").forEach(function (x) { x.classList.remove("on"); });
            b.classList.add("on");
            state.status = b.getAttribute("data-status");
            state.page = 1;
            render();
        });
    }
    if (cfg.from) {
        document.getElementById(cfg.from).addEventListener("change", function () {
            state.from = this.value; state.page = 1; render();
        });
    }
    if (cfg.to) {
        document.getElementById(cfg.to).addEventListener("change", function () {
            state.to = this.value; state.page = 1; render();
        });
    }
    if (cfg.clear) {
        document.getElementById(cfg.clear).addEventListener("click", function () {
            if (cfg.from) document.getElementById(cfg.from).value = "";
            if (cfg.to) document.getElementById(cfg.to).value = "";
            state.from = ""; state.to = ""; state.page = 1; render();
        });
    }
    render();
}