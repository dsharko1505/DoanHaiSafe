<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style type="text/css">
        body { background: #f5f7fb; }
        .hai-dashboard, .hai-dashboard * { font-family: "Segoe UI", Tahoma, Arial, sans-serif !important; letter-spacing: 0 !important; }
        .hai-dashboard { color: #0f172a; }
        .hai-dashboard * { box-sizing: border-box; }

        .hai-hero {
            position: relative;
            overflow: hidden;
            border-radius: 22px;
            padding: 30px 34px;
            margin: 12px 0 22px 0;
            color: #fff;
            background:
                radial-gradient(circle at 90% 10%, rgba(255,255,255,.22), transparent 28%),
                linear-gradient(135deg, #0b3a82 0%, #1178f2 48%, #12b9c9 100%);
            box-shadow: 0 18px 40px rgba(17, 120, 242, .22);
        }
        .hai-hero:before {
            content: "";
            position: absolute;
            width: 280px;
            height: 280px;
            border-radius: 50%;
            right: -85px;
            bottom: -150px;
            background: rgba(255,255,255,.16);
        }
        .hai-hero-inner {
            position: relative;
            z-index: 2;
            display: flex;
            justify-content: space-between;
            gap: 24px;
            align-items: center;
            flex-wrap: wrap;
        }
        .hai-hero-badge {
            display: inline-flex;
            align-items: center;
            gap: 8px;
            padding: 7px 12px;
            border-radius: 999px;
            background: rgba(255,255,255,.16);
            border: 1px solid rgba(255,255,255,.22);
            font-size: 13px;
            margin-bottom: 12px;
        }
        .hai-hero h1 {
            margin: 0 0 10px 0;
            font-size: 30px;
            font-weight: 600;
            letter-spacing: 0;
            line-height: 1.15;
        }
        .hai-hero p {
            margin: 0;
            max-width: 780px;
            line-height: 1.65;
            font-size: 15px;
            opacity: .96;
        }
        .hai-hero-actions {
            min-width: 220px;
            text-align: right;
        }
        .hai-ai-btn {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 9px;
            min-width: 185px;
            padding: 13px 22px;
            background: #fff;
            color: #0f6fe8 !important;
            border-radius: 999px;
            font-weight: 600;
            text-decoration: none !important;
            box-shadow: 0 12px 24px rgba(0,0,0,.14);
            transition: all .2s ease;
        }
        .hai-ai-btn:hover { transform: translateY(-2px); box-shadow: 0 16px 28px rgba(0,0,0,.18); }
        .hai-hero-meta {
            margin-top: 14px;
            display: flex;
            justify-content: flex-end;
            gap: 8px;
            flex-wrap: wrap;
        }
        .hai-chip {
            display: inline-block;
            padding: 6px 10px;
            border-radius: 999px;
            background: rgba(255,255,255,.16);
            border: 1px solid rgba(255,255,255,.20);
            font-size: 12px;
            font-weight: 500;
        }

        .hai-stat-card {
            position: relative;
            overflow: hidden;
            background: #fff;
            border: 1px solid rgba(226,232,240,.9);
            border-radius: 18px;
            padding: 22px 22px 18px 22px;
            margin-bottom: 22px;
            min-height: 142px;
            box-shadow: 0 10px 26px rgba(15, 23, 42, .06);
            transition: transform .2s ease, box-shadow .2s ease, border-color .2s ease;
            cursor: pointer;
        }
        .hai-stat-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 18px 36px rgba(15, 23, 42, .10);
            border-color: rgba(59,130,246,.28);
        }
        .hai-stat-card:after {
            content: "";
            position: absolute;
            width: 130px;
            height: 130px;
            border-radius: 50%;
            right: -55px;
            top: -60px;
            background: var(--soft-color);
        }
        .hai-stat-top {
            display: flex;
            align-items: flex-start;
            justify-content: space-between;
            gap: 12px;
            position: relative;
            z-index: 1;
        }
        .hai-stat-label {
            margin: 0 0 8px 0;
            color: #64748b;
            font-size: 12px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 0;
        }
        .hai-stat-value {
            margin: 0;
            color: var(--main-color);
            font-size: 34px;
            line-height: 1;
            font-weight: 600;
        }
        .hai-stat-desc {
            margin-top: 8px;
            color: #94a3b8;
            font-size: 13px;
        }
        .hai-stat-icon {
            flex: 0 0 54px;
            width: 54px;
            height: 54px;
            border-radius: 16px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: var(--main-color);
            color: #fff;
            font-size: 22px;
            box-shadow: 0 12px 22px var(--shadow-color);
            position: relative;
            z-index: 1;
        }
        .hai-progress {
            margin-top: 18px;
            height: 6px;
            border-radius: 999px;
            background: #eef2f7;
            overflow: hidden;
            position: relative;
            z-index: 1;
        }
        .hai-progress span {
            display: block;
            height: 100%;
            width: var(--progress-width);
            background: var(--main-color);
            border-radius: 999px;
        }

        .hai-card {
            background: #fff;
            border: 1px solid rgba(226,232,240,.9);
            border-radius: 18px;
            box-shadow: 0 10px 26px rgba(15,23,42,.06);
            margin-bottom: 22px;
            overflow: hidden;
        }
        .hai-card-header {
            padding: 18px 20px;
            border-bottom: 1px solid #eef2f7;
            display: flex;
            align-items: center;
            justify-content: space-between;
            gap: 12px;
        }
        .hai-card-title {
            margin: 0;
            font-size: 16px;
            font-weight: 600;
            color: #0f172a;
        }
        .hai-card-subtitle {
            margin-top: 3px;
            color: #94a3b8;
            font-size: 12px;
        }
        .hai-card-body { padding: 20px; }
        .hai-tag {
            display: inline-flex;
            align-items: center;
            gap: 6px;
            padding: 7px 11px;
            border-radius: 999px;
            background: #eff6ff;
            color: #1d4ed8;
            font-size: 12px;
            font-weight: 600;
        }

        .hai-ai-feature {
            display: flex;
            gap: 14px;
            padding: 15px 0;
            border-bottom: 1px dashed #e2e8f0;
        }
        .hai-ai-feature:last-child { border-bottom: none; }
        .hai-ai-feature-icon {
            width: 42px;
            height: 42px;
            border-radius: 14px;
            display: flex;
            align-items: center;
            justify-content: center;
            color: #fff;
            background: linear-gradient(135deg, #1178f2, #12b9c9);
            flex: 0 0 42px;
        }
        .hai-ai-feature b { display: block; color: #0f172a; font-size: 14px; margin-bottom: 4px; }
        .hai-ai-feature span { color: #64748b; line-height: 1.55; }
        .hai-ai-score {
            margin-top: 14px;
            border-radius: 16px;
            padding: 16px;
            background: linear-gradient(135deg, #eff6ff, #ecfeff);
            border: 1px solid #dbeafe;
            color: #1e3a8a;
            font-weight: 500;
        }

        .hai-quick-grid {
            display: grid;
            grid-template-columns: repeat(2, minmax(0, 1fr));
            gap: 12px;
        }
        .hai-quick-item {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 15px;
            border-radius: 16px;
            border: 1px solid #eef2f7;
            background: #fff;
            color: #0f172a !important;
            text-decoration: none !important;
            transition: all .2s ease;
        }
        .hai-quick-item:hover { transform: translateY(-2px); border-color: #bfdbfe; background: #f8fbff; }
        .hai-quick-icon {
            width: 40px;
            height: 40px;
            border-radius: 13px;
            display: flex;
            align-items: center;
            justify-content: center;
            background: #eff6ff;
            color: #1178f2;
            flex: 0 0 40px;
        }
        .hai-quick-item b { display: block; font-size: 13px; margin-bottom: 2px; }
        .hai-quick-item span { color: #94a3b8; font-size: 12px; }

        .hai-chart-wrap { position: relative; height: 300px; width: 100%; }
        .hai-wide-chart { height: 285px; }

        .hai-remind-table { margin-bottom: 0; }
        .hai-remind-table thead tr { background: #f8fafc; }
        .hai-remind-table th {
            border-bottom: 1px solid #e2e8f0 !important;
            color: #475569;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: .5px;
        }
        .hai-remind-table td { vertical-align: middle !important; color: #334155; }

        @media (max-width: 991px) {
            .hai-hero-actions { text-align: left; }
            .hai-hero-meta { justify-content: flex-start; }
            .hai-quick-grid { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="hai-dashboard">
        <div class="hai-hero">
            <div class="hai-hero-inner">
                <div>
                    <div class="hai-hero-badge"><i class="fa fa-shield"></i> Hydraulic AI Safety System</div>
                    <h1>HAISAFE AI ASSISTANT</h1>
                    <p>Quản lý sổ tay an toàn, quy trình vận hành và hỗ trợ tra cứu tài liệu thủy lợi bằng AI. Dữ liệu ưu tiên gồm Luật Thủy lợi, Nghị định, QCVN, quy trình vận hành hồ chứa và tài liệu nội bộ.</p>
                    <div class="hai-hero-meta">
                        <span class="hai-chip"><i class="fa fa-database"></i> SQL Server</span>
                        <span class="hai-chip"><i class="fa fa-file-text-o"></i> Kho tài liệu CMS</span>
                        <span class="hai-chip"><i class="fa fa-comments"></i> CakeAI Widget</span>
                    </div>
                </div>
                <div class="hai-hero-actions">
                    <a class="hai-ai-btn" href="javascript:void(0);" onclick="document.querySelector('.chat-circle, .chat-box, #chat-circle, #btn-chat, .bot-chat')?.click();">
                        <i class="fa fa-comments"></i> Hỏi AI HaiSafe
                    </a>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-3 col-sm-6 col-xs-12">
                <div class="hai-stat-card" style="--main-color:#1178f2; --soft-color:rgba(17,120,242,.10); --shadow-color:rgba(17,120,242,.22); --progress-width:85%;" onclick="sessionStorage.setItem('MenuActive', 8); window.location.href='/Text/TextInternals.html'">
                    <div class="hai-stat-top">
                        <div>
                            <div class="hai-stat-label">Tổng tài liệu</div>
                            <h2 class="hai-stat-value" id="valTongTaiLieu">0</h2>
                            <div class="hai-stat-desc">Sổ tay, quy trình, văn bản</div>
                        </div>
                        <div class="hai-stat-icon"><i class="fa fa-file-text"></i></div>
                    </div>
                    <div class="hai-progress"><span></span></div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6 col-xs-12">
                <div class="hai-stat-card" style="--main-color:#10b981; --soft-color:rgba(16,185,129,.11); --shadow-color:rgba(16,185,129,.22); --progress-width:72%;" onclick="sessionStorage.setItem('MenuActive', 8); window.location.href='/Text/TextInternals.html'">
                    <div class="hai-stat-top">
                        <div>
                            <div class="hai-stat-label">Sổ tay an toàn</div>
                            <h2 class="hai-stat-value" id="valSoTayAnToan">0</h2>
                            <div class="hai-stat-desc">Tài liệu nội bộ</div>
                        </div>
                        <div class="hai-stat-icon"><i class="fa fa-book"></i></div>
                    </div>
                    <div class="hai-progress"><span></span></div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6 col-xs-12">
                <div class="hai-stat-card" style="--main-color:#06b6d4; --soft-color:rgba(6,182,212,.11); --shadow-color:rgba(6,182,212,.22); --progress-width:63%;" onclick="sessionStorage.setItem('MenuActive', 13); window.location.href='/User/Users.html'">
                    <div class="hai-stat-top">
                        <div>
                            <div class="hai-stat-label">Nhân sự</div>
                            <h2 class="hai-stat-value" id="valTongNhanSu">0</h2>
                            <div class="hai-stat-desc">Kỹ sư, công nhân, quản trị</div>
                        </div>
                        <div class="hai-stat-icon"><i class="fa fa-users"></i></div>
                    </div>
                    <div class="hai-progress"><span></span></div>
                </div>
            </div>
            <div class="col-md-3 col-sm-6 col-xs-12">
                <div class="hai-stat-card" style="--main-color:#7c3aed; --soft-color:rgba(124,58,237,.11); --shadow-color:rgba(124,58,237,.22); --progress-width:78%; cursor:default;">
                    <div class="hai-stat-top">
                        <div>
                            <div class="hai-stat-label">Lượt hỏi AI</div>
                            <h2 class="hai-stat-value" id="valLuotHoiAI">0</h2>
                            <div class="hai-stat-desc">Ước tính theo nhật ký hệ thống</div>
                        </div>
                        <div class="hai-stat-icon"><i class="fa fa-comments"></i></div>
                    </div>
                    <div class="hai-progress"><span></span></div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 col-sm-12">
                <div class="hai-card">
                    <div class="hai-card-header">
                        <div>
                            <h3 class="hai-card-title">Trợ lý AI HaiSafe</h3>
                            <div class="hai-card-subtitle">Tra cứu tài liệu bằng ngôn ngữ tự nhiên</div>
                        </div>
                        <span class="hai-tag"><i class="fa fa-bolt"></i> AI</span>
                    </div>
                    <div class="hai-card-body">
                        <div class="hai-ai-feature">
                            <div class="hai-ai-feature-icon"><i class="fa fa-search"></i></div>
                            <div><b>Tra cứu quy trình nhanh</b><span>Tìm nội dung trong sổ tay, luật, nghị định và quy chuẩn thủy lợi.</span></div>
                        </div>
                        <div class="hai-ai-feature">
                            <div class="hai-ai-feature-icon"><i class="fa fa-shield"></i></div>
                            <div><b>Ưu tiên nguồn đã kiểm soát</b><span>Phản hồi dựa trên tài liệu đã được quản trị viên đưa vào hệ thống.</span></div>
                        </div>
                        <div class="hai-ai-feature">
                            <div class="hai-ai-feature-icon"><i class="fa fa-database"></i></div>
                            <div><b>Gắn với kho tri thức CMS</b><span>CMS lưu trữ, cập nhật và kiểm soát nguồn dữ liệu phục vụ AI.</span></div>
                        </div>
                        <div class="hai-ai-score">Tỷ lệ phản hồi tham khảo: <span id="valTyLeAI">96%</span></div>
                    </div>
                </div>
            </div>

            <div class="col-md-8 col-sm-12">
                <div class="hai-card">
                    <div class="hai-card-header">
                        <div>
                            <h3 class="hai-card-title">Cơ cấu tài liệu an toàn</h3>
                            <div class="hai-card-subtitle">Thống kê số tài liệu theo từng thể loại</div>
                        </div>
                        <span class="hai-tag"><i class="fa fa-bar-chart"></i> Thống kê</span>
                    </div>
                    <div class="hai-card-body">
                        <div class="hai-chart-wrap">
                            <canvas id="barChart2"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 col-sm-12">
                <div class="hai-card">
                    <div class="hai-card-header">
                        <div>
                            <h3 class="hai-card-title">Truy cập nhanh</h3>
                            <div class="hai-card-subtitle">Các chức năng sử dụng thường xuyên</div>
                        </div>
                    </div>
                    <div class="hai-card-body">
                        <div class="hai-quick-grid">
                            <a class="hai-quick-item" href="/Text/TextInternals.html" onclick="sessionStorage.setItem('MenuActive', 8);">
                                <span class="hai-quick-icon"><i class="fa fa-folder-open"></i></span>
                                <span><b>Sổ tay an toàn</b><span>Danh sách tài liệu</span></span>
                            </a>
                            <a class="hai-quick-item" href="/Text/EditTextInternal.html" onclick="sessionStorage.setItem('MenuActive', 8);">
                                <span class="hai-quick-icon"><i class="fa fa-plus"></i></span>
                                <span><b>Thêm tài liệu</b><span>Cập nhật kho CMS</span></span>
                            </a>
                            <a class="hai-quick-item" href="/Internal/Documents.html" onclick="sessionStorage.setItem('MenuActive', 19);">
                                <span class="hai-quick-icon"><i class="fa fa-newspaper-o"></i></span>
                                <span><b>Tin tức</b><span>Thông tin nội bộ</span></span>
                            </a>
                            <a class="hai-quick-item" href="/User/Users.html" onclick="sessionStorage.setItem('MenuActive', 13);">
                                <span class="hai-quick-icon"><i class="fa fa-user"></i></span>
                                <span><b>Nhân sự</b><span>Tài khoản & quyền</span></span>
                            </a>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-8 col-sm-12">
                <div class="hai-card">
                    <div class="hai-card-header">
                        <div>
                            <h3 class="hai-card-title">Hoạt động hệ thống theo tháng</h3>
                            <div class="hai-card-subtitle">Số lượt tra cứu / thao tác được ghi nhận từ nhật ký</div>
                        </div>
                        <span class="hai-tag"><i class="fa fa-line-chart"></i> SystemLog</span>
                    </div>
                    <div class="hai-card-body">
                        <div class="hai-chart-wrap hai-wide-chart">
                            <canvas id="barChart1"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-md-12">
                <div class="hai-card">
                    <div class="hai-card-header">
                        <div>
                            <h3 class="hai-card-title">Tài liệu, thông báo và nhắc nhở hôm nay</h3>
                            <div class="hai-card-subtitle">Tổng hợp các nội dung cần chú ý trong hệ thống</div>
                        </div>
                    </div>
                    <div class="hai-card-body" style="padding-top:0;">
                        <table id="datatable-checkbox" class="table hai-remind-table bulk_action">
                            <thead>
                                <tr>
                                    <th width="20%">Danh mục</th>
                                    <th width="80%">Nội dung</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Literal ID="ltrWork" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrNotification" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrMeeting" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrText" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrInner" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrInExForm" runat="server"></asp:Literal>
                                <asp:Literal ID="ltrCalendar" runat="server"></asp:Literal>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        function animateNumber(id, value) {
            var el = document.getElementById(id);
            if (!el) return;
            var end = parseInt(value || 0, 10);
            var start = 0;
            var duration = 650;
            var startTime = null;
            function tick(timestamp) {
                if (!startTime) startTime = timestamp;
                var progress = Math.min((timestamp - startTime) / duration, 1);
                var current = Math.floor(progress * (end - start) + start);
                el.innerText = current;
                if (progress < 1) requestAnimationFrame(tick);
            }
            requestAnimationFrame(tick);
        }

        document.addEventListener("DOMContentLoaded", function () {
            Chart.defaults.font.family = "Arial, sans-serif";
            Chart.defaults.plugins.tooltip.backgroundColor = 'rgba(255, 255, 255, 0.98)';
            Chart.defaults.plugins.tooltip.titleColor = '#0f172a';
            Chart.defaults.plugins.tooltip.bodyColor = '#475569';
            Chart.defaults.plugins.tooltip.borderColor = '#e2e8f0';
            Chart.defaults.plugins.tooltip.borderWidth = 1;
            Chart.defaults.plugins.tooltip.padding = 12;
            Chart.defaults.plugins.tooltip.boxPadding = 6;
            Chart.defaults.plugins.tooltip.usePointStyle = true;

            fetch('Default.aspx/GetDashboardData', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' }
            })
                .then(response => response.json())
                .then(res => {
                    var data = JSON.parse(res.d);

                    animateNumber('valTongTaiLieu', data.TongTaiLieu || 0);
                    animateNumber('valSoTayAnToan', data.SoTayAnToan || 0);
                    animateNumber('valTongNhanSu', data.TongNhanSu || 0);
                    animateNumber('valLuotHoiAI', data.LuotHoiAI || 0);
                    document.getElementById('valTyLeAI').innerText = (data.TyLeTraLoiAI || 96) + '%';

                    var ctxLine = document.getElementById('barChart1').getContext('2d');
                    var gradientLine = ctxLine.createLinearGradient(0, 0, 0, 285);
                    gradientLine.addColorStop(0, 'rgba(17,120,242,0.30)');
                    gradientLine.addColorStop(1, 'rgba(17,120,242,0.02)');

                    new Chart(ctxLine, {
                        type: 'line',
                        data: {
                            labels: data.LabelBieuDo1 && data.LabelBieuDo1.length > 0 ? data.LabelBieuDo1 : ['Chưa có dữ liệu'],
                            datasets: [{
                                label: 'Lượt tra cứu / thao tác',
                                data: data.DataBieuDo1 && data.DataBieuDo1.length > 0 ? data.DataBieuDo1 : [0],
                                borderColor: '#1178f2',
                                backgroundColor: gradientLine,
                                borderWidth: 3,
                                fill: true,
                                tension: 0.42,
                                pointBackgroundColor: '#fff',
                                pointBorderColor: '#1178f2',
                                pointBorderWidth: 3,
                                pointRadius: 4,
                                pointHoverRadius: 7
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            plugins: { legend: { display: false } },
                            scales: {
                                x: { grid: { display: false }, ticks: { color: '#64748b', font: { size: 12, weight: '600' } } },
                                y: { grid: { color: '#e2e8f0' }, beginAtZero: true, ticks: { color: '#64748b', font: { size: 12 }, precision: 0 } }
                            }
                        }
                    });

                    new Chart(document.getElementById('barChart2').getContext('2d'), {
                        type: 'bar',
                        data: {
                            labels: data.LabelBieuDo2 && data.LabelBieuDo2.length > 0 ? data.LabelBieuDo2 : ['Chưa có dữ liệu'],
                            datasets: [{
                                label: 'Số tài liệu',
                                data: data.DataBieuDo2 && data.DataBieuDo2.length > 0 ? data.DataBieuDo2 : [0],
                                backgroundColor: ['#1178f2', '#10b981', '#f59e0b', '#06b6d4', '#7c3aed', '#ef4444'],
                                borderRadius: 12,
                                maxBarThickness: 50
                            }]
                        },
                        options: {
                            responsive: true,
                            maintainAspectRatio: false,
                            plugins: { legend: { display: false } },
                            scales: {
                                x: { grid: { display: false }, ticks: { color: '#64748b', font: { size: 12, weight: '600' } } },
                                y: { grid: { color: '#e2e8f0' }, beginAtZero: true, ticks: { color: '#64748b', font: { size: 12 }, precision: 0 } }
                            }
                        }
                    });
                })
                .catch(error => console.error('Lỗi lấy dữ liệu Dashboard:', error));
        });
    </script>
</asp:Content>
