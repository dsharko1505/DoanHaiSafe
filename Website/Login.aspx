<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=UTF-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1"/>
    
    
    <link rel="icon" href="/css/img/logo-haisafe.png?v=999" type="image/png" />    
            
    <link href="/css/public.css?v=2" rel="stylesheet"/>
    <link href="/Assets/font-awesome/css/font-awesome.min.css" rel="stylesheet"/>
    <link href="/Assets/icheck/skins/all.css" rel="stylesheet"/>
    <link href="/css/me.css?v=2" rel="stylesheet"/>
    
    <link href="https://fonts.googleapis.com/css2?family=Montserrat:wght@400;600;800&display=swap" rel="stylesheet" />

    <title>Đăng nhập - Hệ thống HaiSafe</title>

    <style>
        body, html {
            height: 100%;
            margin: 0;
            font-family: 'Montserrat', sans-serif !important;
            background-color: #ffffff; 
            overflow-x: hidden; 
        }

        .wave-container {
            position: fixed;
            bottom: 0;
            left: 0;
            width: 100%;
            overflow: hidden;
            line-height: 0;
            z-index: 0;
            pointer-events: none;
        }
        .wave-container svg {
            position: relative;
            display: block;
            width: calc(137% + 1.3px);
            height: 250px;
        }
        .wave-container .shape-fill { fill: #e3f2fd; } 

        .main-wrapper {
            display: flex;
            height: 100vh;
            width: 100vw;
            position: relative;
            z-index: 1;
        }

        /* CỘT TRÁI */
        .left-col {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            width: 50%;
            padding: 2rem;
        }
        .brand-logo {
            display: flex;
            flex-direction: column;
            align-items: center;
            margin-bottom: 25px;
        }
        .brand-logo img {
            width: 80px;
            height: 80px;
            object-fit: cover;
            border-radius: 50%;
            margin-bottom: 15px;
            box-shadow: 0 4px 15px rgba(0,0,0,0.1);
        }
        .brand-logo h1 {
            font-weight: 800;
            font-size: 28px;
            color: #0b3a82; 
            letter-spacing: 1.5px;
            margin: 0;
        }
        .brand-logo p {
            font-size: 13px;
            font-weight: 600;
            color: #64748b;
            margin-top: 5px;
            text-transform: uppercase;
            letter-spacing: 1px;
            text-align: center;
            margin-bottom: 0;
        }
        .illustration { max-width: 90%; height: auto; }

        /* CỘT PHẢI */
        .right-col {
            display: flex;
            align-items: center;
            justify-content: center;
            width: 50%;
            padding: 2rem;
        }
        .login-box {
            background-color: #f4f8fc; 
            padding: 50px;
            border-radius: 20px;
            width: 100%;
            max-width: 480px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.03);
        }
        .login-box .greeting {
            font-size: 16px;
            color: #4a5568;
            margin-bottom: 5px;
        }
        .login-box .greeting strong { color: #1877f2; font-weight: 800; }
        .login-box .title {
            font-size: 28px;
            font-weight: 800;
            color: #2d3748;
            margin-bottom: 20px;
            margin-top: 0;
        }
        
        .form-group { margin-bottom: 20px; text-align: left; }
        .form-group label {
            font-weight: 600;
            color: #4a5568;
            font-size: 14px;
            margin-bottom: 8px;
            display: block;
        }
        .form-control {
            height: 50px;
            border-radius: 8px;
            border: 1px solid #cbd5e0;
            padding: 10px 15px;
            font-size: 14px;
            background-color: #fff;
            width: 100%;
            box-sizing: border-box;
        }
        .form-control:focus {
            border-color: #1877f2;
            box-shadow: 0 0 0 0.2rem rgba(24, 119, 242, 0.25);
            outline: none;
        }

        .forgot-link {
            text-align: center;
            margin-top: -10px;
            margin-bottom: 20px;
        }
        .forgot-link a {
            color: #1877f2;
            font-size: 13px;
            text-decoration: none;
            font-weight: 600;
        }
        .forgot-link a:hover {
            text-decoration: underline;
        }

        .check-remember { margin-bottom: 25px; text-align: left; display: flex; align-items: center; }
        .check-remember label { margin-left: 8px; font-weight: 600; color: #4a5568; font-size: 14px; cursor: pointer; margin-bottom: 0; }

        .btn-login {
            background-color: #1877f2;
            border: none;
            height: 50px;
            border-radius: 8px;
            font-size: 16px;
            font-weight: 600;
            letter-spacing: 0.5px;
            width: 100%;
            color: white;
            transition: all 0.3s;
            cursor: pointer;
        }
        .btn-login:hover {
            background-color: #145dbf;
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(24, 119, 242, 0.3);
        }

        .quote { text-align: center; margin-bottom: 20px; font-weight: 600; font-size: 14px; min-height: 20px; }

        @media (max-width: 768px) {
            .main-wrapper { flex-direction: column; }
            .left-col, .right-col { width: 100%; height: auto; }
            .left-col { padding-bottom: 0; padding-top: 50px; }
            .illustration { display: none; } 
            .login-box { padding: 30px; }
            .wave-container { display: none; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        
        <!-- HIỆU ỨNG SÓNG NỀN MÀU XANH LƠ -->
        <div class="wave-container">
            <svg data-name="Layer 1" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1200 120" preserveAspectRatio="none">
                <path d="M321.39,56.44c58-10.79,114.16-30.13,172-41.86,82.39-16.72,168.19-17.73,250.45-.39C823.78,31,906.67,72,985.66,92.83c70.05,18.48,146.53,26.09,214.34,3V120H0V95.8C-17.14,96.15,0,95.8,0,95.8C87.3,95.8,174.59,85.2,253.58,68.4C276.12,63.6,298.86,59.8,321.39,56.44Z" class="shape-fill"></path>
            </svg>
        </div>

        <div class="main-wrapper">
            <!-- CỘT TRÁI: Logo & Ảnh minh họa -->
            <div class="left-col">
                <div class="brand-logo">
                    <img src="/css/img/logo-haisafe.png?v=999" alt="HaiSafe Logo" />
                    <h1>HAISAFE</h1>
                    <!-- ĐÃ THÊM DÒNG CHỮ NHỎ HIỆN ĐẠI BÊN DƯỚI -->
                    <p>Hydraulic AI Safety System</p>
                </div>
                <img src="/css/img/illustration.png?v=999" class="illustration" alt="Illustration" />
            </div>

            <!-- CỘT PHẢI: Form đăng nhập -->
            <div class="right-col">
                <asp:Panel ID="pnLogin" CssClass="login-box" DefaultButton="btnLogin" runat="server">
                    <p class="greeting"><strong>HAISAFE</strong> xin chào,</p>
                    <h3 class="title">Đăng nhập hệ thống</h3>
                    
                    <p class="quote">
                        <!-- Thông báo lỗi đăng nhập sẽ hiện ở đây -->
                        <asp:Label ID="lbMessage" Text="" runat="server" ForeColor="#e74c3c"></asp:Label>
                    </p>
                    
                    <div class="form-group">
                        <label>Tên đăng nhập</label>
                        <asp:TextBox ID="txtUsername" placeholder="Nhập tên đăng nhập" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    
                    <div class="form-group" style="margin-bottom: 10px;">
                        <label>Mật khẩu</label>
                        <asp:TextBox ID="txtPassword" placeholder="Nhập mật khẩu" TextMode="Password" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>  
                    
                    <div class="forgot-link">
                        <a href="#">Quên mật khẩu, vui lòng liên hệ người quản trị để được hỗ trợ</a>
                    </div>
                    
                    <div class="skin-flat check-remember">
                        <asp:CheckBox ID="ckbRemember" Checked="true" runat="server" />
                        <asp:Label ID="lbRemember" AssociatedControlID="ckbRemember" Text="Ghi nhớ đăng nhập" runat="server"></asp:Label>
                    </div>   
                    
                    <asp:Button ID="btnLogin" CssClass="btn-login" OnClick="btnLogin_Click" Text="Đăng nhập" runat="server" />   
                </asp:Panel>
            </div>
        </div>

        <script src="/Assets/jquery/dist/jquery.min.js"></script>
        <script src="/Assets/icheck/icheck.js"></script>
        <script type="text/javascript">
            $(document).ready(function () {
                $('.skin-flat input').iCheck({
                    checkboxClass: 'icheckbox_flat-blue',
                    radioClass: 'iradio_flat-blue'
                });

                // Giữ Session
                setInterval(function () {
                    $.ajax({
                        type: "POST",
                        url: "/Services/Login.asmx/KeepSession",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function () { },
                        error: function (msg) { }
                    });
                }, 1000);
            });
        </script>
    </form>
</body>
</html>