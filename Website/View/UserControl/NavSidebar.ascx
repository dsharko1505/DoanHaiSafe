<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NavSidebar.ascx.cs" Inherits="View_UserControl_NavSidebar" %>

<!-- Chèn font chữ Montserrat từ Google Fonts cho xịn xò -->
<link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@800&display=swap" rel="stylesheet">

<div class="col-md-3 left_col">
    <div class="left_col scroll-view">
    
    <!-- KHU VỰC ĐÃ ĐƯỢC SỬA: LOGO VÀ FONT CHỮ HAISAFE (Đã Fix Cache + Fix Lỗi Màu Nền) -->
    <div class="navbar nav_title" style="border: 0; height: auto; padding: 15px 10px; background-color: transparent !important;">
        <a href="/" class="site_title" style="display: flex; align-items: center; padding-left: 5px; text-decoration: none; background-color: transparent !important;">
            
            <!-- Bí kíp ?v=999 giúp ép trình duyệt tải hình cá mập mới nhất, không dùng cache cũ -->
            <img src="/css/img/logo-haisafe.png?v=999" alt="HaiSafe Logo" style="width: 45px; height: 45px; border-radius: 50%; object-fit: cover; border: 2px solid rgba(255,255,255,0.8); box-shadow: 0 0 10px rgba(0,0,0,0.3); margin-right: 12px; background-color: #ffffff;" />
            
            <!-- Chữ HAISAFE với font mới, ép màu trắng -->
            <span style="font-family: 'Montserrat', sans-serif; font-weight: 800; font-size: 20px; letter-spacing: 1.5px; color: #0b3a82 !important; text-transform: uppercase;">HAISAFE</span>
        </a>
    </div>
    <!-- KẾT THÚC KHU VỰC SỬA -->

    <div class="clearfix"></div>
    <div id="sidebar-menu" class="main_menu_side hidden-print main_menu">
        <div class="menu_section">
        <ul class="nav side-menu">
            <li><asp:HyperLink ID="hplHome" runat="server"><i class="fa fa-home"></i> Trang chủ</asp:HyperLink>            
            </li>
            <li><asp:HyperLink ID="hplMWork" runat="server"><i class="fa fa-tasks" aria-hidden="true"></i> Quản lý công việc <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">                    
                    <li><asp:HyperLink ID="hplAddWork" runat="server"><i class="fa fa-plus"></i> Thêm công việc</asp:HyperLink></li>                               
                    <li><asp:HyperLink ID="hplWorks" runat="server"><i class="fa fa-list-alt"></i> Công việc đã tạo</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplExecuteWork" runat="server"><i class="fa fa-arrow-circle-left"></i> Công việc được giao</asp:HyperLink></li>                                    
                    <li><asp:HyperLink ID="hplViewWork" runat="server"><i class="fa fa-eye"></i> Công việc được xem</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplSystemWork" runat="server"><i class="fa fa-eye"></i> Quản lý công việc</asp:HyperLink></li> 
                    <li><asp:HyperLink ID="hplProjects" runat="server"><i class="fa fa-clipboard"></i> Quản lý dự án</asp:HyperLink></li>                
                    <li><asp:HyperLink ID="hplDiscussion" runat="server"><i class="fa fa-comments"></i> Thảo luận</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplStatisticWork" runat="server"><i class="fa fa-pie-chart"></i> Thống kê</asp:HyperLink></li>                                
                </ul>
            </li>
            <li>
                <asp:HyperLink ID="hplMNotification" runat="server"><i class="fa fa-bell" aria-hidden="true"></i> Thông báo <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplAddNot" runat="server"><i class="fa fa-plus"></i> Thêm thông báo</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplNotifications" runat="server"><i class="fa fa-list-alt"></i> Danh sách thông báo</asp:HyperLink></li>                    
                    <li><asp:HyperLink ID="hplMLeader2" runat="server"><i class="fa fa-list"></i> Quản lý lãnh đạo</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplCatNot" runat="server"><i class="fa fa-list"></i> Quản lý thể loại</asp:HyperLink></li>
                </ul>
            </li>          
            <li class="hidden">
                <asp:HyperLink ID="hplMService" runat="server"><i class="fa fa-book" aria-hidden="true"></i> Quản lý dịch vụ <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">                    
                    <li><asp:HyperLink ID="hplServicesRentOut" runat="server"><i class="fa fa-list"></i> Dịch vụ cho thuê </asp:HyperLink></li>                                        
                    <li><asp:HyperLink ID="hplServices" runat="server"><i class="fa fa-list"></i> Dịch vụ được thuê </asp:HyperLink></li>                                        
                    <li><asp:HyperLink ID="hplServiceCustomers" runat="server"><i class="fa fa-list"></i> Khách hàng/Đối tác</asp:HyperLink></li>                    
                    <li><asp:HyperLink ID="hplCatService" runat="server"><i class="fa fa-list"></i> Quản lý loại dịch vụ</asp:HyperLink></li>
                </ul>
            </li>          
            <li>
                <asp:HyperLink ID="hplNotificationMember" runat="server"><i class="fa fa-bell" aria-hidden="true"></i> Thông báo</asp:HyperLink>
            </li>
            <li>
                <asp:HyperLink ID="hplMInvation" runat="server"><i class="fa fa-users" aria-hidden="true"></i> Giấy mời họp <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplAddInvation" runat="server"><i class="fa fa-plus"></i> Thêm giấy mời họp</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplMeetings" runat="server"><i class="fa fa-list-alt"></i> Danh sách giấy mời họp</asp:HyperLink></li>                    
                    <li><asp:HyperLink ID="hplMLeader" runat="server"><i class="fa fa-list"></i> Quản lý lãnh đạo</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplMCatMeeting" runat="server"><i class="fa fa-list"></i> Quản lý thể loại</asp:HyperLink></li>
                </ul>
            </li>
            <li>
                <asp:HyperLink ID="hplInvationMember" runat="server"><i class="fa fa-users" aria-hidden="true"></i> Giấy mời họp</asp:HyperLink>
            </li> 
            <li>
                <asp:HyperLink ID="hplMText" runat="server"><i class="fa fa-file-word-o" aria-hidden="true"></i> Sổ tay an toàn <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplTextInternal" runat="server"> <i class="fa fa-file-text"></i> Danh sách tài liệu</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplGroupText" runat="server"><i class="fa fa-list"></i> Quy trình vận hành</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplSouceText" runat="server"><i class="fa fa-list"></i> Nguồn tài liệu</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplCatText" runat="server"><i class="fa fa-list"></i> Thể loại tài liệu</asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplVideos" runat="server"><i class="fa fa-film"></i> Hướng dẫn nhanh </asp:HyperLink></li>     
                </ul>
            </li>
            <li><asp:HyperLink ID="hplDocuments" runat="server"> <i class="fa fa-file-text"></i> Tin tức </asp:HyperLink></li> 
            
            <li>
                <asp:HyperLink ID="hplMEstate" runat="server"><i class="fa fa-etsy" aria-hidden="true"></i>Quản lý tài sản<span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">                    
                    <li><asp:HyperLink ID="hplEstates" runat="server"><i class="fa fa-list"></i> Danh sách tài sản</asp:HyperLink></li>                    
                    <li><asp:HyperLink ID="hplEstateCategory" runat="server"><i class="fa fa-list"></i> Quản lý thể loại</asp:HyperLink></li>                     
                    <li style="display:none;"><asp:HyperLink ID="hplMembers" runat="server"><i class="fa fa-users"></i>Quản lý thành viên</asp:HyperLink></li>
                </ul>
            </li>
              
            <li><asp:HyperLink ID="hplMVacationTime" runat="server"><i class="fa fa-calendar-times-o"></i>Đơn xin nghỉ phép <span class="fa fa-chevron-down"></span> </asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplAddVacation" runat="server"><i class="fa fa-user-plus"></i> Thêm đơn nghỉ phép </asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplMgerVacation" runat="server"><i class="fa fa-list-alt"></i> Đơn nghỉ phép của bạn </asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplStatisticsVacation" runat="server"><i class="fa fa-list-alt"></i> Quản lý đơn nghỉ phép </asp:HyperLink></li>                  
                </ul>
            </li>            
            <li>
                <asp:HyperLink ID="hplPersonal" runat="server"><i class="fa fa-briefcase" aria-hidden="true"></i>Cá nhân<span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplDocumentsP" runat="server"><i class="fa fa-file-archive-o"></i> Tài liệu của bạn</asp:HyperLink></li>  
                    <li><asp:HyperLink ID="hplDocumentsS" runat="server"><i class="fa fa-share-alt"></i> Tài liệu được chia sẻ</asp:HyperLink></li>  
                    <li><asp:HyperLink ID="hplCalendars" runat="server"><i class="fa fa-calendar-check-o"></i> Lịch làm việc</asp:HyperLink></li>                      
                    <li><asp:HyperLink ID="hplBusinessCard" runat="server"><i class="fa fa-address-card"></i> Danh thiếp</asp:HyperLink></li>                      
                </ul>
            </li>
            <li><asp:HyperLink ID="hplMUser" runat="server"><i class="fa fa-user"></i> Tài khoản <span class="fa fa-chevron-down"></span></asp:HyperLink>
            <ul class="nav child_menu">
                <li><asp:HyperLink ID="hplAddUser" runat="server"><i class="fa fa-user-plus"></i> Thêm tài khoản</asp:HyperLink></li>
                <li><asp:HyperLink ID="hplUsers" runat="server"><i class="fa fa-list-alt"></i> Danh sách tài khoản</asp:HyperLink></li>
                <li><asp:HyperLink ID="hplUsersGroup" runat="server"><i class="fa fa-list-alt"></i> Quản lý phòng ban </asp:HyperLink></li>                  
            </ul>
            </li>
            <li><asp:HyperLink ID="hplMSystem" runat="server"><i class="fa fa-database"></i> Hệ thống <span class="fa fa-chevron-down"></span></asp:HyperLink>
                <ul class="nav child_menu">
                    <li><asp:HyperLink ID="hplSystemLogs" runat="server"><i class="fa fa-file-text-o" aria-hidden="true"></i> Nhật ký hệ thống </asp:HyperLink></li>
                    <li><asp:HyperLink ID="hplSetting" runat="server"><i class="fa fa-cog" aria-hidden="true"></i> Cấu hình hệ thống </asp:HyperLink></li>
                </ul>
            </li>
        </ul>
        </div>              
    </div>
    <!-- /sidebar menu -->
    </div>
</div>