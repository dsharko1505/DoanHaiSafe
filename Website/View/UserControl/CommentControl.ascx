<%@ Control Language="C#" AutoEventWireup="true" CodeFile="CommentControl.ascx.cs" Inherits="View_UserControl_CommentControl" %>
<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>
<%@ Register Src="~/View/UserControl/AddFiles2.ascx" TagPrefix="uc1" TagName="AddFiles2" %>
<%@ Register Src="~/View/UserControl/AttractmentList.ascx" TagPrefix="uc1" TagName="AttractmentList" %>

<asp:UpdatePanel ID="UpdatePanel1" runat="server">
<ContentTemplate>
    <asp:Repeater ID="repComments" runat="server">
    <ItemTemplate>
    <div class="x_panel"> 
        <div class="x_title title-comment">
            <h2><%# Eval("Fullname") %></h2>      
            <span class="text-muted">Vào lúc: <%# SystemControl.Connect.Helper.ShowDateTime(Convert.ToDateTime(Eval("CreateDate"))) %></span>  
            <div class="clearfix"></div>
        </div>     
        <div class="x_content">   
            <div class="text">
                <%# Eval("Content") %>
            </div>
            <asp:HiddenField ID="hdfID" Value='<%# Eval("ID") %>' runat="server" />
            <table class="table table-hover mtop10">         
                <uc1:AttractmentList runat="server" ID="AttractmentList" />
            </table>
        </div>
    </div>
    </ItemTemplate>
    </asp:Repeater>
</ContentTemplate>
</asp:UpdatePanel>  
<asp:Panel ID="pnEditor" CssClass="x_panel" runat="server">     
    <div class="x_title title-comment">
        <h2>Phản hồi của bạn</h2>        
        <div class="clearfix"></div>
    </div>           
    <div class="x_content over">  
      <%--  <asp:UpdateProgress ID="udpgReport" AssociatedUpdatePanelID="udpReport" runat="server">
            <ProgressTemplate>
                <div class="loadding"></div>
            </ProgressTemplate>
        </asp:UpdateProgress>
        <asp:UpdatePanel ID="udpReport" runat="server">
        <ContentTemplate>--%>
            <p> <asp:Label ID="lbMessageReport" runat="server"></asp:Label>  </p> 
                    
            <CKEditor:CKEditorControl ID="txtContent" runat="server" Height="150" CssClass="txteditor">
            </CKEditor:CKEditorControl>

            <div class="form-horizontal form-label-left input_mask mtop10">
                <uc1:AddFiles2 runat="server" ID="AddFiles2" />
            </div>      
                                                                    
            <div class="form-group mtop10">
                <asp:Button ID="btnSubmit" CssClass="btn btn-primary btn-comment1" OnClick="btnSubmit_Click" Text="Gửi phản hồi" runat="server" />                                  
            </div>  
     <%--   </ContentTemplate>
        </asp:UpdatePanel>  --%>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-comment1").click(function () {
                return confirm("Hành động này sẽ gửi tin nhắn đến các thành viên liên quan. Bạn có chắc chắn ?");
            });
        });
    </script>
</asp:Panel>