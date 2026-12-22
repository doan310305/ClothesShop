<%@ Page Title="Trang chủ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="ClothesShop._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .home { padding-top: 24px; }
        .home h2.section-title { margin: 48px 0 20px; font-size: 20px; }

        /* Banner */
        .hero { position: relative; height: 360px; border-radius: 12px; background: #F5F5F5; overflow: hidden; }
        .hero-slide { position: absolute; inset: 0; display: flex; flex-direction: column; justify-content: center; padding: 0 48px; background-size: cover; background-position: center; opacity: 0; transition: opacity .6s; pointer-events: none; }
        .hero-slide.active { opacity: 1; pointer-events: auto; }
        .hero-tag { margin: 0 0 12px; font-size: 12px; color: #6B6B6B; text-transform: uppercase; }
        .hero-title { margin: 0 0 12px; font-size: 32px; font-weight: 700; color: #111111; }
        .hero-sub { margin: 0 0 20px; max-width: 420px; color: #6B6B6B; }
        .hero-btns { display: flex; gap: 12px; }
        .hero-dots { position: absolute; left: 48px; bottom: 16px; display: flex; gap: 8px; }
        .hero-dots button { width: 8px; height: 8px; padding: 0; border: 0; border-radius: 4px; background: #C8C8C8; cursor: pointer; }
        .hero-dots button.active { background: #111111; width: 20px; }

        /* Danh mục */
        .cat-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 24px; }
       
                .cat-card.cat-extra { display: none; }
        .cat-grid.open .cat-card.cat-extra { display: flex; }
        .cat-more { display: flex; justify-content: center; margin-top: 16px; }
                       .cat-card { display: flex; align-items: flex-end; height: 200px; padding: 16px; border-radius: 8px; background: #111111; color: #fff; font-size: 18px; font-weight: 600; text-shadow: 0 1px 3px rgba(0,0,0,.4); }
        .cat-card:hover { opacity: .92; }
        .cat-card.has-img { background-size: cover; background-position: center; }

        /* Sản phẩm */
        .product-card .btn { width: 100%; margin-top: 8px; }
        .no-img { display: flex; align-items: center; justify-content: center; width: 100%; height: 100%; color: #6B6B6B; font-size: 12px; }

        /* Banner sale */
        .sale-banner { display: flex; align-items: center; justify-content: space-between; gap: 16px; margin-top: 48px; padding: 32px 40px; border-radius: 12px; background: #111111; color: #fff; }
        .sale-banner h2 { margin: 0 0 4px; font-size: 20px; }
        .sale-banner p { margin: 0; color: #C8C8C8; font-size: 14px; }
        .sale-banner .btn { background: #fff; color: #111111; border-color: #fff; }

        @media (max-width: 1024px) { .cat-grid { grid-template-columns: repeat(2, 1fr); } }
        @media (max-width: 768px) {
            .hero { height: 300px; }
            .hero-slide { padding: 0 24px; }
            .hero-dots { left: 24px; }
            .hero-title { font-size: 24px; }
            .cat-grid { gap: 16px; }
            .cat-card { height: 140px; }
            .sale-banner { flex-direction: column; align-items: flex-start; padding: 24px; }
        }
    </style>

    <main class="container home">
        <section class="hero" id="hero">
            <asp:Literal ID="litBanner" runat="server"></asp:Literal>
            <div class="hero-dots" id="heroDots"></div>
        </section>

        <h2 class="section-title">Danh mục</h2>
                <div class="cat-grid" id="catGrid">
            <asp:Literal ID="litCategories" runat="server"></asp:Literal>
        </div>
        <div class="cat-more">
            <button type="button" class="btn btn-outline" id="catMore" style="display:none">Xem thêm</button>
        </div>

        <h2 class="section-title">Sản phẩm nổi bật</h2>
        <div class="product-grid">
            <asp:Literal ID="litProducts" runat="server"></asp:Literal>
        </div>

        <section class="sale-banner">
            <div>
                <h2>Sale cuối năm - giảm đến 30%</h2>
                <p>Áp dụng cho áo khoác và phụ kiện đến hết 31/12.</p>
            </div>
            <a class="btn" href="<%= ResolveUrl("~/Pages/Products.aspx?cat=4") %>">Mua ngay</a>
        </section>
    </main>

    <script>
        // Banner tự chuyển slide mỗi 4 giây
        (function () {
            var slides = document.querySelectorAll("#hero .hero-slide");
            var dotsBox = document.getElementById("heroDots");
            if (slides.length === 0) return;

            var current = 0;
            var timer = null;
            var dots = [];

            for (var i = 0; i < slides.length; i++) {
                (function (index) {
                    var d = document.createElement("button");
                    d.type = "button";
                    d.setAttribute("aria-label", "Slide " + (index + 1));
                    d.addEventListener("click", function () { show(index); restart(); });
                    dotsBox.appendChild(d);
                    dots.push(d);
                })(i);
            }

            function show(n) {
                current = n;
                for (var j = 0; j < slides.length; j++) {
                    slides[j].classList.toggle("active", j === n);
                    dots[j].classList.toggle("active", j === n);
                }
            }
            function restart() {
                clearInterval(timer);
                timer = setInterval(function () { show((current + 1) % slides.length); }, 4000);
            }

            show(0);
            restart();
        })();
    </script>
        <script>
            // Chỉ hiện 4 danh mục đầu, bấm "Xem thêm" để hiện hết
            (function () {
                var grid = document.getElementById("catGrid");
                var btn = document.getElementById("catMore");
                var cards = grid.querySelectorAll(".cat-card");
                if (cards.length <= 4) return;
                for (var i = 4; i < cards.length; i++) cards[i].classList.add("cat-extra");
                btn.style.display = "inline-flex";
                btn.addEventListener("click", function () {
                    var open = grid.classList.toggle("open");
                    btn.textContent = open ? "Thu gọn" : "Xem thêm";
                });
            })();
        </script>
</asp:Content>