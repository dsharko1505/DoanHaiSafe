<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="TextInternals.aspx.cs" Inherits="View_Text_TextInternals" %>
<%@ Register Src="~/View/Text/TextsControl.ascx" TagPrefix="uc1" TagName="TextsControl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .haisafe-doc-page {
            padding-bottom: 30px;
            font-family: "Segoe UI", Tahoma, Arial, sans-serif !important;
        }
        .doc-hero {
            position: relative;
            overflow: hidden;
            border-radius: 18px;
            padding: 26px 30px;
            margin-bottom: 22px;
            color: #fff;
            background: linear-gradient(135deg, #0f6cf5 0%, #11b7c8 100%);
            box-shadow: 0 16px 35px rgba(15, 108, 245, .22);
        }
        .doc-hero:after {
            content: "";
            position: absolute;
            width: 210px;
            height: 210px;
            right: -52px;
            top: -70px;
            border-radius: 50%;
            background: rgba(255,255,255,.18);
        }
        .doc-hero h3 {
            color: #fff;
            font-size: 24px;
            line-height: 1.35;
            margin: 0 0 8px 0;
            font-weight: 500;
            letter-spacing: normal;
        }
        .doc-hero p {
            color: rgba(255,255,255,.92);
            margin: 0;
            max-width: 760px;
            line-height: 1.7;
            font-size: 14px;
        }
        .doc-actions {
            display: flex;
            gap: 10px;
            justify-content: flex-end;
            flex-wrap: wrap;
            margin-top: 16px;
        }
        .doc-actions .btn {
            border-radius: 999px !important;
            padding: 10px 18px;
            font-weight: 500;
            border: 0;
            box-shadow: 0 10px 24px rgba(15, 108, 245, .20);
        }
        .doc-shell {
            border: 0 !important;
            border-radius: 18px !important;
            background: #fff;
            box-shadow: 0 14px 35px rgba(15, 23, 42, .08);
            padding: 0 !important;
        }
        .doc-shell .x_content {
            padding: 0 !important;
        }
        .doc-modern-tabs {
            padding: 18px 18px 0 18px;
        }
        .doc-modern-tabs .bar_tabs {
            border-bottom: 1px solid #e6edf7 !important;
            background: transparent !important;
            margin: 0 !important;
            padding-left: 0 !important;
        }
        .doc-modern-tabs .bar_tabs > li > a {
            border: 0 !important;
            border-radius: 12px 12px 0 0 !important;
            color: #667085 !important;
            font-weight: 500;
            padding: 12px 18px !important;
        }
        .doc-modern-tabs .bar_tabs > li.active > a,
        .doc-modern-tabs .bar_tabs > li > a:hover {
            color: #0f6cf5 !important;
            background: #f1f7ff !important;
            border-bottom: 3px solid #0f6cf5 !important;
        }
        .doc-filter-box {
            background: #f8fbff;
            border: 1px solid #e6edf7;
            border-radius: 16px;
            padding: 15px;
            margin: 18px 0;
        }
        .doc-filter-box .form-control {
            height: 42px;
            border-radius: 10px;
            border-color: #d8e2f0;
            box-shadow: none;
        }
        .doc-filter-box .btn {
            height: 42px;
            border-radius: 10px !important;
            font-weight: 500;
            padding-left: 22px;
            padding-right: 22px;
        }
        .doc-list-wrap {
            padding: 0 18px 18px 18px;
        }
        .doc-card {
            position: relative;
            display: flex;
            gap: 16px;
            padding: 18px;
            margin-bottom: 14px;
            border: 1px solid #e6edf7;
            border-radius: 18px;
            background: #fff;
            transition: all .18s ease;
        }
        .doc-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 16px 34px rgba(15, 23, 42, .10);
            border-color: #cfe1ff;
        }
        .doc-icon {
            width: 52px;
            height: 52px;
            min-width: 52px;
            display: flex;
            align-items: center;
            justify-content: center;
            border-radius: 16px;
            color: #0f6cf5;
            background: linear-gradient(135deg, #eff6ff, #e0f2fe);
            font-size: 24px;
        }
        .doc-content {
            flex: 1;
            min-width: 0;
        }
        .doc-title {
            display: block;
            color: #111827 !important;
            font-size: 15px;
            font-weight: 500;
            line-height: 1.45;
            margin-bottom: 8px;
        }
        .doc-title:hover {
            color: #0f6cf5 !important;
        }
        .doc-badges {
            display: flex;
            flex-wrap: wrap;
            gap: 8px;
            margin: 4px 0 8px 0;
        }
        .doc-badge {
            display: inline-flex;
            align-items: center;
            gap: 5px;
            padding: 5px 10px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 500;
            color: #2563eb;
            background: #eff6ff;
        }
        .doc-badge.green { color: #059669; background: #ecfdf5; }
        .doc-badge.orange { color: #d97706; background: #fff7ed; }
        .doc-badge.purple { color: #7c3aed; background: #f5f3ff; }
        .doc-meta {
            color: #667085;
            font-size: 12px;
            line-height: 1.7;
        }
        .doc-actions-inline {
            min-width: 175px;
            display: flex;
            justify-content: flex-end;
            align-items: center;
        }
        .doc-actions-inline .btn-group {
            display: flex;
            gap: 6px;
            flex-wrap: wrap;
            justify-content: flex-end;
        }
        .doc-actions-inline .btn {
            border-radius: 10px !important;
            border: 0 !important;
            min-width: 34px;
            box-shadow: none;
        }
        .doc-actions-inline .btn-info { background: #e0f2fe !important; color: #0284c7 !important; }
        .doc-actions-inline .btn-default { background: #f3f4f6 !important; color: #374151 !important; }
        .doc-actions-inline .btn-warning { background: #fef3c7 !important; color: #b45309 !important; }
        .doc-actions-inline .btn-danger { background: #fee2e2 !important; color: #dc2626 !important; }
        .doc-actions-inline .btn-primary { background: #dbeafe !important; color: #1d4ed8 !important; }
        .doc-empty {
            padding: 18px;
            border-radius: 14px;
            background: #fff7ed;
            color: #c2410c;
            border: 1px dashed #fed7aa;
            margin: 0 18px 18px 18px;
            font-weight: 500;
        }
        .pagination > li > a, .pagination > li > span {
            border-radius: 10px !important;
            margin-left: 5px;
            border-color: #e5e7eb;
            color: #0f6cf5;
            font-weight: 500;
        }
        .pagination > .active > a {
            background: #0f6cf5 !important;
            border-color: #0f6cf5 !important;
        }
        @media (max-width: 768px) {
            .doc-card { flex-direction: column; }
            .doc-actions-inline { min-width: 0; justify-content: flex-start; }
            .doc-actions { justify-content: flex-start; }
        }

        /* Đồng bộ font với trang Hướng dẫn nhanh */
        .haisafe-doc-page,
        .haisafe-doc-page * {
            font-family: "Segoe UI", Tahoma, Arial, sans-serif !important;
            letter-spacing: 0 !important;
        }
        .doc-hero h3,
        .doc-title {
            font-weight: 600 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="haisafe-doc-page">
    <div class="doc-hero">
        <h3><asp:Literal ID="ltrTitle" Text="Kho sổ tay an toàn" runat="server"></asp:Literal></h3>
        <p>Quản lý tập trung luật, nghị định, QCVN, quy trình kỹ thuật, sổ tay vận hành và các tài liệu căn cứ phục vụ tra cứu an toàn công trình thủy lợi.</p>
        <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>
    </div>

    <asp:Panel ID="Panel1" CssClass="doc-actions" runat="server">
        <asp:HyperLink ID="hplAddFolder" CssClass="btn btn-primary" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm thư mục</asp:HyperLink>
        <asp:HyperLink ID="hplAddTextInternal" CssClass="btn btn-primary" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm tài liệu</asp:HyperLink>
    </asp:Panel>

    <div class="row mtop10">
        <div class="col-md-12 col-xs-12">
            <div class="x_panel doc-shell">
                <div class="x_content">
                    <uc1:TextsControl runat="server" id="TextsControl" />
                </div>
            </div>
        </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
</asp:Content>
