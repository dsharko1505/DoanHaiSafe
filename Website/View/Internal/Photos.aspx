<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="Photos.aspx.cs" Inherits="View_Internal_Photos" %>

<%@ Register Src="~/View/UserControl/Pager.ascx" TagPrefix="uc1" TagName="Pager" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">    
    <h3><asp:Literal ID="ltrTitle" Text="Thư viện ảnh" runat="server"></asp:Literal></h3>
    <asp:Label ID="lbTitleSmall" runat="server"></asp:Label>    
</div>
<div class="row mtop10">
    <div class="col-md-12 col-xs-12">        
        <div class="x_panel"> 
        <asp:Panel ID="pnToolbox" DefaultButton="btnSearch" CssClass="row mbot10 x_title" runat="server">
            <div class="col-md-3 col-xs-12">
                <asp:TextBox ID="txtSearch" placeholder="Nhập từ khóa..." CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 col-xs-12">
                <asp:Button ID="btnSearch" OnClick="btnSearch_Click" CssClass="btn btn-primary" Text="Tìm" runat="server" />
            </div>
            <asp:HyperLink ID="hplAddPhotos" CssClass="btn btn-primary col-md-2 col-xs-12 pull-right" runat="server"><i class="fa fa-plus-circle" aria-hidden="true"></i> Thêm album ảnh mới</asp:HyperLink>                      
        </asp:Panel>                                           
        <div class="x_content">                          
            <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>  
            <div class="overflow_hidden">
            <asp:Repeater ID="repMedias" OnItemCommand="repMedias_ItemCommand" runat="server">
                <ItemTemplate>
                    <div class="col-md-55">
                        <div class="thumbnail">
                          <div class="image view view-first">
                            <img src="<%# Eval("Thumbnail") %>" alt="image">
                            <div class="mask no-caption">                              
                              <a class="contain" href="<%# SystemControl.Connect.Link.PhotoDetail(Convert.ToInt32(Eval("ID"))) %>"></a>
                              <div class="tools tools-bottom">
                                  <a href="<%# SystemControl.Connect.Link.PhotoDetail(Convert.ToInt32(Eval("ID"))) %>"><i class="fa fa-eye"></i></a>
                                  <asp:HyperLink ID="hplEdit" NavigateUrl='<%# SystemControl.Connect.Link.EditPhoto(Convert.ToInt32(Eval("ID"))) %>'
                                      runat="server"><i class="fa fa-pencil"></i></asp:HyperLink>
                                  <asp:LinkButton ID="lnkDelete" CssClass="btn-delete" CommandName="delete" CommandArgument='<%# Eval("ID") %>' runat="server"><i class="fa fa-trash"></i></asp:LinkButton>                                                                
                              </div>
                            </div>
                          </div>
                          <div class="caption">
                            <strong>
                                <a href="<%# SystemControl.Connect.Link.PhotoDetail(Convert.ToInt32(Eval("ID"))) %>"><%# Eval("Name") %></a>
                            </strong>
                          </div>
                        </div>
                      </div>
                </ItemTemplate>
            </asp:Repeater>
            </div> 
            <uc1:Pager runat="server" ID="Pager" />
        </div>
        </div>
    </div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            $(".btn-delete").click(function () {
                return confirm("Dữ liệu xóa sẽ không khôi phục được. Bạn có chắc chắn !");
            });

        });
    </script>
</asp:Content>
