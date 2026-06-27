<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditTextInternal.aspx.cs" Inherits="View_Text_EditTextInternal" %>
<%@ Register Src="~/View/Text/NavText.ascx" TagPrefix="uc1" TagName="NavText" %>
<%@ Register Src="~/View/UserControl/AddFiles.ascx" TagPrefix="uc1" TagName="AddFiles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="/Assets/bootstrap-datetimepicker/build/css/bootstrap-datetimepicker.css" rel="stylesheet" />
    <style type="text/css">
        /* =============================
           HaiSafe - Form thêm/sửa tài liệu
           Đồng bộ font theo giao diện Hướng dẫn nhanh
        ============================= */
        .haisafe-doc-form,
        .haisafe-doc-form * {
            font-family: "Segoe UI", Tahoma, Arial, sans-serif !important;
            letter-spacing: 0 !important;
        }

        .haisafe-doc-form {
            padding: 0 2px 30px 2px;
        }

        .doc-form-hero {
            position: relative;
            overflow: hidden;
            border-radius: 16px;
            padding: 26px 30px;
            margin-bottom: 22px;
            color: #fff;
            background: linear-gradient(120deg, #0f61d8 0%, #0c94e8 54%, #18b8c8 100%);
            box-shadow: 0 12px 28px rgba(15, 97, 216, .18);
        }

        .doc-form-hero:after {
            content: "";
            position: absolute;
            width: 240px;
            height: 240px;
            right: -55px;
            top: -70px;
            border-radius: 50%;
            background: rgba(255, 255, 255, .16);
        }

        .doc-form-hero h3 {
            margin: 0 0 10px 0;
            font-size: 26px;
            font-weight: 600;
            color: #fff;
        }

        .doc-form-hero p {
            margin: 0;
            max-width: 820px;
            color: rgba(255, 255, 255, .92);
            line-height: 1.65;
            font-size: 14px;
        }

        .doc-form-hero .hero-actions {
            margin-top: 18px;
        }

        .doc-form-hero .btn-hero {
            display: inline-block;
            border-radius: 999px;
            padding: 9px 16px;
            margin-right: 8px;
            color: #0f61d8;
            background: #fff;
            border: 1px solid rgba(255,255,255,.3);
            font-weight: 600;
            text-decoration: none;
            box-shadow: 0 8px 20px rgba(0,0,0,.08);
        }

        .doc-form-hero .btn-hero-outline {
            color: #fff;
            background: rgba(255,255,255,.12);
            border-color: rgba(255,255,255,.45);
            box-shadow: none;
        }

        .doc-form-shell {
            background: #fff;
            border: 1px solid #e7edf5;
            border-radius: 16px;
            box-shadow: 0 10px 30px rgba(15, 23, 42, .06);
            overflow: hidden;
        }

        .doc-form-head {
            padding: 18px 22px;
            border-bottom: 1px solid #eef2f7;
            background: linear-gradient(180deg, #ffffff 0%, #fbfdff 100%);
        }

        .doc-form-head h4 {
            margin: 0 0 5px 0;
            color: #102a43;
            font-weight: 600;
            font-size: 17px;
        }

        .doc-form-head p {
            margin: 0;
            color: #718096;
            font-size: 13px;
        }

        .doc-form-body {
            padding: 22px;
        }

        .doc-section-card {
            border: 1px solid #e9eff7;
            border-radius: 14px;
            background: #fff;
            margin-bottom: 18px;
            overflow: hidden;
        }

        .doc-section-title {
            display: flex;
            align-items: center;
            gap: 10px;
            padding: 14px 18px;
            background: #f7faff;
            border-bottom: 1px solid #e9eff7;
        }

        .doc-section-title .section-icon {
            width: 34px;
            height: 34px;
            border-radius: 10px;
            display: inline-flex;
            align-items: center;
            justify-content: center;
            color: #0f6fe8;
            background: #eaf3ff;
            font-size: 15px;
        }

        .doc-section-title h5 {
            margin: 0;
            color: #12355b;
            font-size: 15px;
            font-weight: 600;
        }

        .doc-section-title small {
            display: block;
            color: #718096;
            margin-top: 2px;
            font-size: 12px;
        }

        .doc-section-content {
            padding: 18px;
        }

        .haisafe-doc-form .form-group {
            margin-bottom: 16px;
        }

        .haisafe-doc-form .control-label {
            color: #1f2937;
            font-size: 13px;
            font-weight: 600;
            padding-top: 9px;
        }

        .haisafe-doc-form .form-control {
            border-radius: 9px;
            min-height: 38px;
            border: 1px solid #d8e2ef;
            box-shadow: none;
            color: #1f2937;
            font-size: 13px;
            background-color: #fff;
        }

        .haisafe-doc-form textarea.form-control {
            min-height: 78px;
            resize: vertical;
        }

        .haisafe-doc-form .form-control:focus {
            border-color: #2f80ed;
            box-shadow: 0 0 0 3px rgba(47,128,237,.10);
        }

        .field-help {
            margin-top: 6px;
            font-size: 12px;
            color: #8795a8;
        }

        .message-wrap {
            margin-bottom: 12px;
        }

        .message-wrap .text-danger {
            display: block;
            padding: 10px 12px;
            border-radius: 10px;
            background: #fff5f5;
            border: 1px solid #ffd6d6;
            color: #d93025 !important;
        }

        .doc-action-bar {
            padding: 18px;
            border-top: 1px solid #eef2f7;
            background: #fbfdff;
            text-align: right;
        }

        .btn-save-doc,
        .btn-reset-doc {
            border-radius: 10px !important;
            padding: 10px 20px !important;
            min-width: 105px;
            font-weight: 600 !important;
            border: none !important;
        }

        .btn-save-doc {
            color: #fff !important;
            background: linear-gradient(120deg, #0f6fe8, #1187f2) !important;
            box-shadow: 0 8px 18px rgba(15,111,232,.22) !important;
        }

        .btn-reset-doc {
            margin-left: 8px;
            color: #334155 !important;
            background: #eef3f8 !important;
        }

        .doc-side-panel {
            background: #fff;
            border: 1px solid #e7edf5;
            border-radius: 16px;
            box-shadow: 0 10px 30px rgba(15, 23, 42, .06);
            padding: 16px;
        }

        .side-note {
            border-radius: 14px;
            padding: 15px;
            margin-bottom: 14px;
            background: #f8fbff;
            border: 1px solid #e8f1ff;
            color: #536579;
            font-size: 13px;
            line-height: 1.55;
        }

        .side-note strong {
            display: block;
            color: #12355b;
            margin-bottom: 5px;
            font-size: 14px;
        }

        .doc-side-panel .btn,
        .doc-side-panel a {
            border-radius: 10px !important;
        }

        .icon-calendar {
            position: relative;
        }

        .icon-calendar:after {
            content: "\f073";
            font-family: FontAwesome !important;
            position: absolute;
            right: 25px;
            top: 9px;
            color: #6b7c93;
            pointer-events: none;
        }

        @media (max-width: 991px) {
            .doc-form-hero {
                padding: 22px;
            }
            .doc-form-body {
                padding: 16px;
            }
            .doc-action-bar {
                text-align: left;
            }
            .btn-reset-doc {
                margin-left: 0;
                margin-top: 8px;
            }
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="haisafe-doc-form">
    <div class="doc-form-hero">
        <h3><asp:Literal ID="ltrTitle" runat="server"></asp:Literal></h3>
        <p>Nhập thông tin tài liệu an toàn, phân loại theo thể loại, quy trình vận hành và nguồn tài liệu để phục vụ quản lý tập trung và tra cứu trong hệ thống HaiSafe.</p>
        <div class="hero-actions">
            <a href="/Text/TextInternals.html" class="btn-hero"><i class="fa fa-list"></i> Danh sách tài liệu</a>
            <a href="/Object/Categorys.html?Module=Group_Text" class="btn-hero btn-hero-outline"><i class="fa fa-sitemap"></i> Quy trình vận hành</a>
        </div>
    </div>

    <div class="row">
        <div class="col-md-9 col-sm-12 col-xs-12">
            <div class="doc-form-shell">
                <div class="doc-form-head">
                    <h4><i class="fa fa-file-text-o text-primary"></i> Thông tin tài liệu</h4>
                    <p>Các trường có dấu (*) là thông tin bắt buộc cần nhập trước khi lưu.</p>
                </div>

                <div class="doc-form-body">
                    <div class="message-wrap">
                        <asp:Label ID="lbMessage" runat="server"></asp:Label>
                    </div>

                    <div class="doc-section-card">
                        <div class="doc-section-title">
                            <span class="section-icon"><i class="fa fa-info-circle"></i></span>
                            <div>
                                <h5>Thông tin cơ bản</h5>
                                <small>Tên tài liệu và nhóm phân loại dùng cho tra cứu.</small>
                            </div>
                        </div>
                        <div class="doc-section-content">
                            <div class="form-horizontal form-label-left input_mask">
                                <div class="form-group">
                                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtDescription" runat="server">
                                        <asp:RequiredFieldValidator ID="rfvDescription" runat="server" Text="(*)" ControlToValidate="txtDescription" Display="Dynamic">(*)</asp:RequiredFieldValidator>
                                        Tên tài liệu *</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12">
                                        <asp:Textbox ID="txtDescription" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Ví dụ: Quy định về lập, ban hành và thực hiện quy trình vận hành công trình thủy lợi" runat="server"></asp:Textbox>
                                        <div class="field-help">Tên tài liệu nên rõ ràng để người dùng dễ tìm kiếm và nhận diện.</div>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="ddlCategory" runat="server">Thể loại tài liệu</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12">
                                        <asp:DropDownList ID="ddlCategory" AppendDataBoundItems="true" CssClass="form-control" runat="server">
                                            <asp:ListItem Value="0">-- Chọn thể loại tài liệu --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="ddlHardCopy" runat="server">Quy trình vận hành</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12">
                                        <asp:DropDownList ID="ddlHardCopy" AppendDataBoundItems="true" CssClass="form-control" runat="server">
                                            <asp:ListItem Value="0">-- Chọn quy trình vận hành --</asp:ListItem>
                                        </asp:DropDownList>
                                        <div class="field-help">Tài liệu được chọn tại đây sẽ xuất hiện trong phần “Tài liệu căn cứ” của quy trình vận hành.</div>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="Label4" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="ddlTextSource" runat="server">Nguồn tài liệu</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12">
                                        <asp:DropDownList ID="ddlTextSource" AppendDataBoundItems="true" CssClass="form-control" runat="server">
                                            <asp:ListItem Value="0">-- Chọn nguồn tài liệu --</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="doc-section-card">
                        <div class="doc-section-title">
                            <span class="section-icon"><i class="fa fa-paperclip"></i></span>
                            <div>
                                <h5>Tệp đính kèm</h5>
                                <small>Đính kèm file PDF, Word hoặc tài liệu liên quan.</small>
                            </div>
                        </div>
                        <div class="doc-section-content">
                            <div class="form-horizontal form-label-left input_mask">
                                <uc1:AddFiles runat="server" ID="AddFiles" />
                            </div>
                        </div>
                    </div>

                    <div class="doc-section-card">
                        <div class="doc-section-title">
                            <span class="section-icon"><i class="fa fa-calendar-check-o"></i></span>
                            <div>
                                <h5>Thông tin hiệu lực</h5>
                                <small>Ngày ban hành, ngày hết hiệu lực và ghi chú nội bộ.</small>
                            </div>
                        </div>
                        <div class="doc-section-content">
                            <div class="form-horizontal form-label-left input_mask">
                                <div class="form-group">
                                    <asp:Label ID="Label5" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtSignDate" runat="server">Ngày ban hành</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12 icon-calendar">
                                        <asp:Textbox ID="txtSignDate" CssClass="form-control txtDate" placeholder="dd/MM/yyyy" runat="server"></asp:Textbox>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="Label6" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtTimeHanding" runat="server">Ngày hết hiệu lực</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12 icon-calendar">
                                        <asp:Textbox ID="txtTimeHanding" CssClass="form-control txtDate" placeholder="dd/MM/yyyy" runat="server"></asp:Textbox>
                                    </div>
                                </div>

                                <div class="form-group">
                                    <asp:Label ID="Label7" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtInternalNote" runat="server">Ghi chú nội bộ</asp:Label>
                                    <div class="col-md-9 col-sm-9 col-xs-12">
                                        <asp:Textbox ID="txtInternalNote" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Ghi chú chỉ dùng cho quản trị viên hoặc người quản lý tài liệu" runat="server"></asp:Textbox>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="doc-action-bar">
                    <asp:Button ID="btnSubmit" OnClick="btnSubmit_Click" CssClass="btn btn-save-doc" Text="Lưu tài liệu" runat="server" />
                    <asp:Button ID="btnCancel" OnClick="btnCancel_Click" CssClass="btn btn-reset-doc" Text="Làm mới" runat="server" />
                </div>
            </div>
        </div>

        <div class="col-md-3 col-sm-12 col-xs-12">
            <div class="doc-side-panel">
                <div class="side-note">
                    <strong><i class="fa fa-lightbulb-o"></i> Gợi ý nhập liệu</strong>
                    Chọn đúng quy trình vận hành để tài liệu xuất hiện trong playbook tương ứng. Tệp đính kèm nên đặt tên rõ ràng, ưu tiên PDF hoặc văn bản chính thức.
                </div>
                <uc1:NavText runat="server" ID="NavText" />
            </div>
        </div>
    </div>
</div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script src="/Assets/moment/min/moment.min.js"></script>
    <script src="/Assets/bootstrap-datetimepicker/build/js/bootstrap-datetimepicker.min.js"></script>
    <script type="text/javascript">
        $('.txtDate').datetimepicker({ format: 'DD/MM/YYYY' });
    </script>
</asp:Content>
