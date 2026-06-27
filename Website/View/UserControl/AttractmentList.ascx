<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AttractmentList.ascx.cs" Inherits="View_UserControl_AttractmentList" %>
<tr>
    <td width="25%"><asp:Literal ID="ltrName" runat="server"></asp:Literal></td>
    <td>
        <table>
        <asp:Repeater ID="repAttractment" runat="server">
        <ItemTemplate>
            <tr>
                <td>
                    <a href="<%# Eval("Url").ToString().Replace("%26","___") %>"><%# Eval("FileName") %></a>
                </td>
                <td style="padding-left:20px;">
                    <%# GetPreviewButton(Eval("Url"), Eval("FileName")) %>
                    <a class="btn btn-primary btn-xs" title="Tải về" href="<%# "/Download.aspx?File=" + Eval("Url").ToString() %>"><i class="fa fa-cloud-download" aria-hidden="true"></i></a>
                </td>
            </tr>
        </ItemTemplate>
        </asp:Repeater>
        </table>
        <asp:Label ID="ltrMessage" runat="server"></asp:Label>
    </td>
</tr>

<!-- Modal xem tài liệu trực tiếp -->
<div class="modal fade" id="modalXemTaiLieu" tabindex="-1" role="dialog" aria-labelledby="modalTenFile">
    <div class="modal-dialog" role="document" style="width:90%;max-width:1100px;margin:30px auto;">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-label="Đóng">&times;</button>
                <h4 class="modal-title" id="modalTenFile"></h4>
            </div>
            <div class="modal-body" style="padding:0;height:80vh;">
                <iframe id="iframeXemTaiLieu" src="" style="width:100%;height:100%;border:none;" allowfullscreen></iframe>
            </div>
            <div class="modal-footer" style="padding:8px 15px;">
                <small class="text-muted"><i class="fa fa-info-circle"></i> Xem PDF trực tiếp bằng trình duyệt.</small>
                <button type="button" class="btn btn-default btn-sm" data-dismiss="modal">Đóng</button>
            </div>
        </div>
    </div>
</div>
<script>
(function () {
    if (window._xemTaiLieuInit) return;
    window._xemTaiLieuInit = true;

    window.xemTaiLieu = function (url, ten) {
        document.getElementById('modalTenFile').innerText = ten;
        document.getElementById('iframeXemTaiLieu').src = url;
        $('#modalXemTaiLieu').modal('show');
    };

    $('#modalXemTaiLieu').on('hidden.bs.modal', function () {
        document.getElementById('iframeXemTaiLieu').src = '';
    });
}());
</script>
