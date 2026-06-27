<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Categorys.aspx.cs" Inherits="View_Object_Categorys" %>
<%@ Register Src="~/View/Text/NavText.ascx" TagPrefix="uc1" TagName="NavText" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function BindEvents() {
            $(document).ready(function () {
                $(".btn-delete-ask").click(function () {
                    return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn ?");
                });
            });
        }
    </script>
    <style type="text/css">
        .process-page { padding: 2px 4px 28px 4px; }
        .process-hero {
            position: relative;
            overflow: hidden;
            border-radius: 20px;
            padding: 30px 34px;
            margin-bottom: 20px;
            color: #fff;
            background: radial-gradient(circle at 88% 8%, rgba(255,255,255,.25), transparent 26%), linear-gradient(135deg, #0b6df6 0%, #0bb6c7 100%);
            box-shadow: 0 16px 36px rgba(15,111,242,.18);
        }
        .process-hero h2 { margin: 0 0 8px 0; font-weight: 850; letter-spacing: .2px; }
        .process-hero p { margin: 0; max-width: 1080px; line-height: 1.65; font-size: 15px; opacity: .96; }
        .process-actions { position: relative; z-index: 2; margin-top: 18px; display: flex; gap: 10px; flex-wrap: wrap; }
        .process-actions .btn { border-radius: 999px; padding: 9px 18px; font-weight: 800; }
        .btn-white { background: #fff; color: #0f6ff2; border: 0; }
        .btn-soft-white { background: rgba(255,255,255,.16); color: #fff; border: 1px solid rgba(255,255,255,.34); }
        .btn-soft-white:hover, .btn-soft-white:focus { color: #fff; background: rgba(255,255,255,.24); }

        .metric-card {
            background: #fff;
            border: 1px solid #edf2f7;
            border-radius: 17px;
            padding: 18px 20px;
            min-height: 96px;
            display: flex;
            align-items: center;
            box-shadow: 0 10px 26px rgba(15,23,42,.055);
            margin-bottom: 18px;
        }
        .metric-icon { width: 52px; height: 52px; border-radius: 15px; display: flex; align-items: center; justify-content: center; font-size: 22px; margin-right: 16px; }
        .metric-label { margin: 0; color: #64748b; font-size: 12px; font-weight: 850; text-transform: uppercase; }
        .metric-value { margin: 4px 0 0 0; color: #0f172a; font-size: 24px; font-weight: 850; }
        .metric-sub { margin: 3px 0 0 0; color: #94a3b8; font-size: 12px; }

        .process-panel { background: #fff; border: 1px solid #edf2f7; border-radius: 20px; box-shadow: 0 10px 30px rgba(15,23,42,.06); margin-bottom: 20px; overflow: hidden; }
        .process-panel-head { padding: 20px 24px; border-bottom: 1px solid #edf2f7; display: flex; align-items: center; justify-content: space-between; gap: 14px; flex-wrap: wrap; }
        .process-panel-title { margin: 0; font-size: 18px; font-weight: 850; color: #0f172a; }
        .process-panel-desc { margin: 6px 0 0 0; color: #64748b; font-size: 13px; line-height: 1.55; }
        .process-search { display: flex; gap: 10px; align-items: center; flex-wrap: wrap; }
        .process-search .form-control { min-width: 280px; border-radius: 12px; height: 40px; }
        .process-search .btn { border-radius: 12px; height: 40px; font-weight: 800; }

        .process-add-box { margin: 18px 20px 8px 20px; padding: 16px 18px; background: #f8fbff; border: 1px solid #e4edf9; border-radius: 16px; }
        .process-add-box .form-control { border-radius: 11px; height: 40px; }
        .process-add-box label { color: #334155; font-size: 13px; font-weight: 850; margin-top: 10px; }
        .btn-add-process { border-radius: 11px; height: 40px; min-width: 46px; font-weight: 850; }

        .process-list { padding: 16px 20px 24px 20px; }
        .process-card { border: 1px solid #e2e8f0; border-radius: 20px; margin-bottom: 20px; background: #fff; overflow: hidden; transition: all .18s ease; }
        .process-card:hover { box-shadow: 0 12px 26px rgba(15,23,42,.08); border-color: #cfe0f2; }
        .process-card-head { padding: 20px 20px 16px 20px; background: linear-gradient(180deg, #ffffff 0%, #f8fbff 100%); display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; }
        .process-badge { display: inline-flex; align-items: center; padding: 6px 12px; border-radius: 999px; background: #e0f2fe; color: #0369a1; font-size: 12px; font-weight: 850; margin-bottom: 10px; }
        .process-index { width: 38px; height: 38px; border-radius: 13px; background: #eff6ff; color: #1d4ed8; font-weight: 850; display: inline-flex; align-items: center; justify-content: center; margin-right: 12px; flex: 0 0 auto; }
        .process-name-line { display: flex; align-items: flex-start; min-width: 0; }
        .process-name { margin: 0; font-size: 17px; font-weight: 850; color: #0f172a; line-height: 1.35; }
        .process-desc { margin: 8px 0 0 50px; color: #64748b; font-size: 13px; line-height: 1.55; }
        .process-meta { margin: 12px 0 0 50px; display: flex; gap: 8px; flex-wrap: wrap; }
        .pill { display: inline-flex; align-items: center; gap: 5px; padding: 5px 10px; border-radius: 999px; font-size: 12px; font-weight: 750; }
        .pill-blue { background: #eff6ff; color: #2563eb; }
        .pill-green { background: #ecfdf5; color: #059669; }
        .pill-gray { background: #f1f5f9; color: #64748b; }
        .process-card-actions { display: flex; gap: 8px; align-items: center; flex-wrap: wrap; justify-content: flex-end; }
        .process-card-actions .btn { border-radius: 10px; font-weight: 750; }
        .inline-edit-box { padding: 0 20px 16px 70px; background: #f8fbff; }
        .inline-edit-box .form-control { border-radius: 10px; margin-bottom: 8px; }

        .workflow-strip { padding: 0 20px 18px 70px; background: #fff; }
        .workflow-strip-title { margin: 0 0 12px 0; color: #0f172a; font-size: 14px; font-weight: 850; }
        .workflow-lane { display: grid; grid-template-columns: repeat(4, 1fr); gap: 12px; }
        .workflow-step { position: relative; min-height: 82px; border: 1px solid #e2e8f0; border-radius: 16px; padding: 13px 14px; background: linear-gradient(180deg,#ffffff,#f8fafc); }
        .workflow-step:after { content: ""; position: absolute; top: 37px; right: -13px; width: 13px; border-top: 2px dashed #cbd5e1; }
        .workflow-step:last-child:after { display: none; }
        .step-no { display: inline-flex; align-items: center; justify-content: center; width: 25px; height: 25px; border-radius: 9px; background: #0f6ff2; color: #fff; font-size: 12px; font-weight: 850; margin-right: 6px; }
        .step-title { display: inline; color: #0f172a; font-size: 13px; font-weight: 850; }
        .step-desc { margin: 8px 0 0 0; color: #64748b; font-size: 12px; line-height: 1.45; }

        .workflow-details { border-top: 1px solid #edf2f7; background: #fbfdff; }
        .workflow-details summary { cursor: pointer; padding: 15px 20px 15px 70px; color: #0f172a; font-weight: 850; outline: none; }
        .workflow-details summary::-webkit-details-marker { color: #0f6ff2; }
        .workflow-body { display: grid; grid-template-columns: minmax(320px, 1fr) minmax(360px, 1.25fr); gap: 18px; padding: 0 20px 20px 70px; }
        .procedure-box, .evidence-box { background: #fff; border: 1px solid #e2e8f0; border-radius: 16px; padding: 16px; }
        .box-title { margin: 0 0 12px 0; font-size: 14px; font-weight: 850; color: #0f172a; }
        .procedure-steps { margin: 0; padding: 0; list-style: none; }
        .procedure-steps li { display: flex; gap: 10px; padding: 11px 0; border-bottom: 1px dashed #e5edf6; color: #475569; line-height: 1.5; }
        .procedure-steps li:last-child { border-bottom: 0; }
        .round-icon { width: 28px; height: 28px; border-radius: 50%; display: inline-flex; align-items: center; justify-content: center; flex: 0 0 auto; background: #eef2ff; color: #4f46e5; }
        .doc-list { margin: 0; padding: 0; list-style: none; }
        .doc-item { padding: 12px 0; border-bottom: 1px dashed #e5edf6; }
        .doc-item:last-child { border-bottom: 0; }
        .doc-title { margin: 0 0 4px 0; font-weight: 850; color: #1e293b; font-size: 14px; line-height: 1.35; }
        .doc-title a { color: #1e293b; }
        .doc-title a:hover { color: #0f6ff2; text-decoration: none; }
        .doc-meta { color: #64748b; font-size: 12px; display: flex; gap: 12px; flex-wrap: wrap; margin-bottom: 8px; }
        .btn-view-doc { border-radius: 9px; font-weight: 750; }
        .empty-docs { padding: 14px 16px; background: #f8fafc; border: 1px dashed #cbd5e1; border-radius: 12px; color: #64748b; font-size: 13px; }
        .empty-docs .btn { margin-top: 10px; border-radius: 9px; font-weight: 750; }
        .empty-state { padding: 32px; text-align: center; color: #64748b; }
        .empty-state i { font-size: 36px; color: #cbd5e1; margin-bottom: 10px; }
        .empty-state h4 { color: #334155; font-weight: 850; }

        @media (max-width: 991px) {
            .process-card-head { display: block; }
            .process-card-actions { justify-content: flex-start; margin-top: 12px; padding-left: 50px; }
            .workflow-strip, .workflow-details summary, .workflow-body, .inline-edit-box { padding-left: 20px; }
            .workflow-lane { grid-template-columns: 1fr; }
            .workflow-step:after { display: none; }
            .workflow-body { grid-template-columns: 1fr; }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="process-page">
        <div class="process-hero">
            <h2><asp:Literal ID="ltrHeroTitle" runat="server"></asp:Literal></h2>
            <p><asp:Literal ID="ltrHeroIntro" runat="server"></asp:Literal></p>
            <div class="process-actions">
                <asp:HyperLink ID="hplAddTextTop" runat="server" CssClass="btn btn-white"><i class="fa fa-plus-circle"></i> Thêm tài liệu căn cứ</asp:HyperLink>
                <asp:HyperLink ID="hplTextListTop" runat="server" CssClass="btn btn-soft-white"><i class="fa fa-folder-open-o"></i> Xem kho sổ tay an toàn</asp:HyperLink>
            </div>
        </div>

        <div class="row">
            <div class="col-md-4 col-sm-4 col-xs-12">
                <div class="metric-card">
                    <div class="metric-icon" style="background:#eff6ff; color:#2563eb;"><i class="fa fa-sitemap"></i></div>
                    <div>
                        <p class="metric-label"><asp:Literal ID="ltrTotalLabel" runat="server"></asp:Literal></p>
                        <h3 class="metric-value"><asp:Literal ID="ltrTotalGroups" runat="server"></asp:Literal></h3>
                        <p class="metric-sub">Nhóm quy trình đang quản lý</p>
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12">
                <div class="metric-card">
                    <div class="metric-icon" style="background:#ecfdf5; color:#059669;"><i class="fa fa-file-text-o"></i></div>
                    <div>
                        <p class="metric-label">Tài liệu căn cứ</p>
                        <h3 class="metric-value"><asp:Literal ID="ltrTotalDocs" runat="server"></asp:Literal></h3>
                        <p class="metric-sub">Văn bản được gắn vào quy trình</p>
                    </div>
                </div>
            </div>
            <div class="col-md-4 col-sm-4 col-xs-12">
                <div class="metric-card">
                    <div class="metric-icon" style="background:#f5f3ff; color:#7c3aed;"><i class="fa fa-check-square-o"></i></div>
                    <div>
                        <p class="metric-label">Cấu trúc quy trình</p>
                        <h3 class="metric-value">4 bước</h3>
                        <p class="metric-sub">Chuẩn bị - Kiểm tra - Thực hiện - Báo cáo</p>
                    </div>
                </div>
            </div>
        </div>

        <div class="process-panel">
            <div class="process-panel-head">
                <div>
                    <h3 class="process-panel-title"><i class="fa fa-tasks" style="color:#0f6ff2;"></i> <asp:Literal ID="ltrListTitle" runat="server"></asp:Literal></h3>
                    <p class="process-panel-desc"><asp:Literal ID="ltrListDesc" runat="server"></asp:Literal></p>
                </div>
                <div class="process-search">
                    <asp:TextBox ID="txtKeyword" runat="server" CssClass="form-control" placeholder="Tìm quy trình hoặc tài liệu căn cứ..."></asp:TextBox>
                    <asp:Button ID="btnSearch" runat="server" CssClass="btn btn-primary" Text="Tìm kiếm" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnResetSearch" runat="server" CssClass="btn btn-default" Text="Làm mới" OnClick="btnResetSearch_Click" />
                </div>
            </div>

            <asp:Panel ID="pnlManageProcess" runat="server" CssClass="process-add-box">
                <div class="row" style="margin-bottom:10px;">
                    <div class="col-md-12 col-sm-12 col-xs-12">
                        <b style="color:#0f172a;"><i class="fa fa-plus-circle" style="color:#0f6ff2;"></i> Thêm mới quy trình vận hành</b>
                        <span style="color:#64748b; margin-left:8px; font-size:13px;">Nhập tên quy trình và mục tiêu để tạo thẻ quy trình mới.</span>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3 col-sm-12 col-xs-12 text-right">
                        <label><asp:Literal ID="ltrNameLabel" runat="server"></asp:Literal></label>
                    </div>
                    <div class="col-md-4 col-sm-12 col-xs-12">
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Ví dụ: Vận hành xả lũ khẩn cấp"></asp:TextBox>
                    </div>
                    <div class="col-md-1 col-sm-12 col-xs-12 text-right">
                        <label>Mục tiêu</label>
                    </div>
                    <div class="col-md-3 col-sm-12 col-xs-12">
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" placeholder="Mô tả mục tiêu / phạm vi quy trình"></asp:TextBox>
                    </div>
                    <div class="col-md-1 col-sm-12 col-xs-12">
                        <asp:LinkButton ID="lbtSave" runat="server" CssClass="btn btn-primary btn-add-process" OnClick="lbtSave_Click"><i class="fa fa-plus"></i> Thêm</asp:LinkButton>
                    </div>
                </div>
            </asp:Panel>

            <div class="process-list">
                <asp:Repeater ID="repCategory" runat="server" OnItemCommand="repCategory_ItemCommand">
                    <ItemTemplate>
                        <div class="process-card">
                            <div class="process-card-head">
                                <div style="flex:1; min-width:0;">
                                    <span class="process-badge"><i class="fa fa-cogs"></i>&nbsp; <%# "QT-" + Convert.ToInt32(Eval("DisplayIndex")).ToString("000") %> · Quy trình vận hành</span>
                                    <div class="process-name-line">
                                        <span class="process-index"><%# Eval("DisplayIndex") %></span>
                                        <div style="min-width:0; width:100%;">
                                            <h4 class="process-name">
                                                <asp:Literal ID="ltrName1" runat="server" Text='<%# FormatText(Eval("Name")) %>'></asp:Literal>
                                                <asp:TextBox ID="txtName1" runat="server" CssClass="form-control" Text='<%# Eval("Name") %>'></asp:TextBox>
                                            </h4>
                                        </div>
                                    </div>
                                    <div class="process-desc">
                                        <b>Mục tiêu:</b> <asp:Literal ID="ltrDescription1" runat="server" Text='<%# FormatDescription(Eval("Description")) %>'></asp:Literal>
                                    </div>
                                    <div class="inline-edit-box" style="display:block; padding-left:50px; padding-top:8px;">
                                        <asp:TextBox ID="txtDescription1" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" Text='<%# Eval("Description") %>'></asp:TextBox>
                                    </div>
                                    <div class="process-meta">
                                        <span class="pill pill-blue"><i class="fa fa-file-text-o"></i> <%# Eval("TotalDocuments") %> tài liệu căn cứ</span>
                                        <span class="pill pill-green"><i class="fa fa-play-circle"></i> Luồng xử lý 4 bước</span>
                                        <span class="pill pill-gray"><i class="fa fa-clock-o"></i> <%# Eval("UpdatedText") %></span>
                                    </div>
                                    <asp:HiddenField ID="hdfID" runat="server" Value='<%# Eval("ID") %>' />
                                </div>
                                <asp:Panel ID="pnlManageActions" runat="server" CssClass="process-card-actions" Visible='<%# CanManageProcess %>'>
                                    <asp:HyperLink ID="hplAddDoc" runat="server" CssClass="btn btn-primary btn-sm" NavigateUrl='<%# Eval("AddDocUrl") %>'><i class="fa fa-plus-circle"></i> Gắn tài liệu</asp:HyperLink>
                                    <asp:LinkButton ID="lbtEdit1" runat="server" CssClass="btn btn-default btn-sm" CommandName="Edit" CommandArgument='<%# Container.ItemIndex %>'><i class="fa fa-pencil"></i> Sửa</asp:LinkButton>
                                    <asp:LinkButton ID="lbtSave1" runat="server" CssClass="btn btn-success btn-sm" CommandName="Update" CommandArgument='<%# Container.ItemIndex %>'><i class="fa fa-save"></i> Lưu</asp:LinkButton>
                                    <asp:LinkButton ID="lbtDelete1" runat="server" CssClass="btn btn-danger btn-sm btn-delete-ask" CommandName="Delete" CommandArgument='<%# Container.ItemIndex %>'><i class="fa fa-trash"></i></asp:LinkButton>
                                </asp:Panel>
                            </div>

                            <div class="workflow-strip">
                                <h5 class="workflow-strip-title"><i class="fa fa-random" style="color:#0f6ff2;"></i> Luồng vận hành chuẩn của quy trình</h5>
                                <div class="workflow-lane">
                                    <div class="workflow-step">
                                        <span class="step-no">1</span><span class="step-title">Chuẩn bị</span>
                                        <p class="step-desc">Xác định tình huống, phạm vi áp dụng và tài liệu cần tra cứu.</p>
                                    </div>
                                    <div class="workflow-step">
                                        <span class="step-no">2</span><span class="step-title">Kiểm tra</span>
                                        <p class="step-desc">Đối chiếu điều kiện vận hành với quy định, QCVN hoặc sổ tay liên quan.</p>
                                    </div>
                                    <div class="workflow-step">
                                        <span class="step-no">3</span><span class="step-title">Thực hiện</span>
                                        <p class="step-desc">Thực hiện thao tác theo tài liệu căn cứ và hướng dẫn vận hành.</p>
                                    </div>
                                    <div class="workflow-step">
                                        <span class="step-no">4</span><span class="step-title">Theo dõi</span>
                                        <p class="step-desc">Ghi nhận kết quả, báo cáo và lưu vết phục vụ kiểm tra sau vận hành.</p>
                                    </div>
                                </div>
                            </div>

                            <details class="workflow-details">
                                <summary><i class="fa fa-eye" style="color:#0f6ff2;"></i> Xem chi tiết quy trình và tài liệu căn cứ</summary>
                                <div class="workflow-body">
                                    <div class="procedure-box">
                                        <h5 class="box-title"><i class="fa fa-check-circle-o" style="color:#059669;"></i> Nội dung thao tác của quy trình</h5>
                                        <ul class="procedure-steps">
                                            <li><span class="round-icon"><i class="fa fa-search"></i></span><span>Tra cứu các tài liệu căn cứ được gắn với quy trình này.</span></li>
                                            <li><span class="round-icon"><i class="fa fa-balance-scale"></i></span><span>Đối chiếu nội dung tài liệu với tình huống vận hành thực tế.</span></li>
                                            <li><span class="round-icon"><i class="fa fa-comments-o"></i></span><span>Có thể sử dụng AI HaiSafe để hỏi nhanh nội dung liên quan trước khi thực hiện.</span></li>
                                            <li><span class="round-icon"><i class="fa fa-pencil-square-o"></i></span><span>Ghi chú, báo cáo hoặc cập nhật tài liệu khi quy trình có thay đổi.</span></li>
                                        </ul>
                                    </div>
                                    <div class="evidence-box">
                                        <h5 class="box-title"><i class="fa fa-folder-open-o" style="color:#0f6ff2;"></i> Tài liệu căn cứ của quy trình</h5>
                                        <asp:Panel ID="pnlDocs" runat="server" Visible='<%# Convert.ToInt32(Eval("TotalDocuments")) > 0 %>'>
                                            <ul class="doc-list">
                                                <asp:Repeater ID="repTexts" runat="server" DataSource='<%# Eval("Documents") %>'>
                                                    <ItemTemplate>
                                                        <li class="doc-item">
                                                            <h5 class="doc-title"><a href='<%# Eval("DetailUrl") %>'><%# FormatText(Eval("Title")) %></a></h5>
                                                            <div class="doc-meta">
                                                                <span><i class="fa fa-tag"></i> <%# FormatText(Eval("CategoryName")) %></span>
                                                                <span><i class="fa fa-book"></i> <%# FormatText(Eval("SourceName")) %></span>
                                                                <span><i class="fa fa-calendar"></i> <%# Eval("SignDateText") %></span>
                                                                <span><i class="fa fa-eye"></i> <%# Eval("ViewsText") %></span>
                                                            </div>
                                                            <a class="btn btn-default btn-xs btn-view-doc" href='<%# Eval("DetailUrl") %>'><i class="fa fa-eye"></i> Xem tài liệu</a>
                                                        </li>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </ul>
                                        </asp:Panel>
                                        <asp:Panel ID="pnlEmptyDocs" runat="server" Visible='<%# Convert.ToInt32(Eval("TotalDocuments")) == 0 %>'>
                                            <div class="empty-docs">
                                                <i class="fa fa-info-circle"></i> Quy trình này chưa có tài liệu căn cứ. Khi thêm tài liệu, chọn đúng mục <b>Quy trình vận hành</b> để tài liệu xuất hiện tại đây.
                                                <asp:Panel ID="pnlEmptyDocManage" runat="server" Visible='<%# CanManageProcess %>'>
                                                    <br />
                                                    <a class="btn btn-primary btn-xs" href='<%# Eval("AddDocUrl") %>'><i class="fa fa-plus"></i> Gắn tài liệu căn cứ</a>
                                                </asp:Panel>
                                            </div>
                                        </asp:Panel>
                                    </div>
                                </div>
                            </details>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Panel ID="pnlEmpty" runat="server" CssClass="empty-state" Visible="false">
                    <i class="fa fa-folder-open-o"></i>
                    <h4>Chưa có quy trình vận hành</h4>
                    <p>Hãy thêm quy trình đầu tiên để quản lý tài liệu theo luồng vận hành.</p>
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
