<%@ Page Title="" Language="C#" MasterPageFile="~/View/MasterPage.master" AutoEventWireup="true" CodeFile="EditUser.aspx.cs" Inherits="View_User_EditUser" %>
<%@ Register Src="NavUser.ascx" TagPrefix="uc1" TagName="NavUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<div class="page-title">
    <div class="">
        <h3><asp:Literal ID="ltrTitle" runat="server"></asp:Literal></h3>
    </div>
</div>
<div class="clearfix"></div>
<div class="row mtop10">
<div class="col-md-8 col-xs-12">
    <div class="x_panel">
        <div class="x_title">
            <h2>Thông tin tài khoản</h2>        
            <div class="clearfix"></div>
        </div>
        <div class="x_content">            
            <div class="form-horizontal form-label-left input_mask">
                <p> <asp:Label ID="lbMessage" runat="server"></asp:Label> </p>                
                <div class="form-group">    
                    <asp:Label ID="Label1" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtUsername" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUsername">(*)</asp:RequiredFieldValidator> Tên đăng nhập *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtUsername" autocomplete="off" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group">    
                    <asp:Label ID="Label2" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtPassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtPassword">(*)</asp:RequiredFieldValidator> Mật khẩu *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtPassword" autocomplete="off" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <%--<div class="form-group">    
                    <asp:Label ID="Label3" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtRepeatPassword" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtRepeatPassword">(*)</asp:RequiredFieldValidator> Nhập lại MK *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtRepeatPassword" autocomplete="off" TextMode="Password" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>          --%>      
            </div>
        </div>
    
        <div class="x_title">
            <h2>Thông tin cá nhân</h2>        
            <div class="clearfix"></div>
        </div>
        <div class="x_content">            
            <div class="form-horizontal form-label-left input_mask">                
                <div class="form-group">    
                    <asp:Label ID="Label4" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtFullname" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtFullname">(*)</asp:RequiredFieldValidator> Họ tên *</asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:Textbox ID="txtFullname" CssClass="form-control col-md-7 col-xs-12" runat="server"></asp:Textbox>                
                    </div>
                </div>
            <asp:UpdatePanel ID="udp1" runat="server">
            <ContentTemplate>
                <div class="form-group">    
                    <asp:Label ID="Label5" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="ddlUserGroup" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="ddlUserGroup" InitialValue="0">(*)</asp:RequiredFieldValidator>
                          Phòng * </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:DropDownList ID="ddlUserGroup" AppendDataBoundItems="true" OnSelectedIndexChanged="ddlUserGroup_SelectedIndexChanged" AutoPostBack="true" CssClass="form-control" runat="server">
                            <asp:ListItem Value="0">-- Chọn Phòng --</asp:ListItem>
                        </asp:DropDownList>
                        
                    </div>
                </div>
                <div class="form-group">    
                    <asp:Label ID="Label6" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="ddlUserType" runat="server">
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="ddlUserType" InitialValue="">(*)</asp:RequiredFieldValidator>
                        Chức vụ * </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:DropDownList ID="ddlUserType" AppendDataBoundItems="true" CssClass="form-control" runat="server">
                            <asp:ListItem Value="">-- Chọn chức vụ --</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                </div>
            </ContentTemplate>
            </asp:UpdatePanel>
                <div class="form-group" style="display:none;">    
                    <asp:Label ID="Label9" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="txtCreateDate" runat="server">
                         Ngày nhận việc </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12 icon-calendar">
                        <asp:Textbox ID="txtCreateDate" placeholder="dd/MM/yyyy" CssClass="form-control col-md-7 col-xs-12 datepicker" runat="server"></asp:Textbox>                
                    </div>
                </div>
                <div class="form-group skin-flat">
                    <asp:Label ID="Label7" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="rdbGender" runat="server">
                        Giới tính </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:RadioButtonList ID="rdbGender" runat="server">
                            <asp:ListItem Value="0">Không xác định</asp:ListItem>
                            <asp:ListItem Value="1">Nam</asp:ListItem>
                            <asp:ListItem Value="2">Nữ</asp:ListItem>
                        </asp:RadioButtonList>
                    </div>
                </div>    

                <div class="form-group skin-flat">
                    <asp:Label ID="Label8" CssClass="control-label col-md-3 col-sm-3 col-xs-12" AssociatedControlID="rdbGender" runat="server">
                        Khóa tài khoản </asp:Label>            
                    <div class="col-md-8 col-sm-8 col-xs-12">
                        <asp:CheckBox ID="ckbBlockUser" runat="server" />
                        <asp:Label ID="lbBlockUser" AssociatedControlID="ckbBlockUser" Text="Khóa" runat="server"></asp:Label>
                    </div>
                </div>
                <div class="form-group">
                    <div class="col-md-8 col-sm-8 col-xs-12 col-md-offset-3">
                        <asp:Button ID="btnSubmit" CssClass="btn btn-danger" OnClick="btnSubmit_Click" Text="Lưu" runat="server" />                  
                        <asp:Button ID="btnCancel" ValidationGroup="other" CssClass="btn btn-primary" OnClick="btnCancel_Click" Text="Xóa" runat="server" />                                      
                    </div>
                </div>    
            </div>
        </div>
    </div>      
</div>
<div class="col-md-3 col-xs-12">
    <uc1:NavUser runat="server" id="NavUser" />
</div>
</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <script type="text/javascript">
        $(document).ready(function () {
            var txtUsername = $('#<%= txtUsername.ClientID %>');
            var msgUsername = $('<small class="text-danger" id="msgUsername" style="display:none;">Tên đăng nhập chỉ được dùng chữ cái (a-z), số (0-9) và dấu gạch dưới (_). Không được có khoảng trắng hoặc ký tự đặc biệt.</small>');
            txtUsername.after(msgUsername);

            // Chặn ký tự không hợp lệ ngay khi gõ
            txtUsername.on('keypress', function (e) {
                var char = String.fromCharCode(e.which);
                if (!/^[a-zA-Z0-9_]$/.test(char)) {
                    e.preventDefault();
                }
            });

            // Validate khi blur (rời khỏi ô)
            txtUsername.on('blur', function () {
                var val = $(this).val();
                if (val !== '' && !/^[a-zA-Z0-9_]+$/.test(val)) {
                    msgUsername.show();
                    $(this).addClass('has-error');
                } else {
                    msgUsername.hide();
                    $(this).removeClass('has-error');
                }
            });

            // Validate trước khi submit
            $('#<%= btnSubmit.ClientID %>').on('click', function (e) {
                var val = txtUsername.val();
                if (!/^[a-zA-Z0-9_]+$/.test(val)) {
                    msgUsername.show();
                    txtUsername.focus();
                    e.preventDefault();
                    return false;
                }
            });
        });
    </script>
</asp:Content>