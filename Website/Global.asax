
<%@ Application Language="C#" %>

<script runat="server">

    void Application_Start(object sender, EventArgs e) 
    {
        Application["PageSize"] = (new SystemControl.ClassDB.SystemSetting()).GetPageSize().Value;
        Application["LimitSystemLog"] = 1000;        
        Application["ExecutionTime"] = (new SystemControl.ClassDB.SystemSetting()).GetExecutionTime().Value;
        Application["ProjectTime"] = (new SystemControl.ClassDB.SystemSetting()).GetProjectTime().Value;
        Application["UpdatePassword"] = (new SystemControl.ClassDB.SystemSetting()).GetUpdatePassword().Value;
        Application["ExpireNotification"] = (new SystemControl.ClassDB.SystemSetting()).GetExpireNotification().Value;
        Application["UnitSent"] = (new SystemControl.ClassDB.SystemSetting()).GetUnitSent().Value;
        Application["UnitReceive"] = (new SystemControl.ClassDB.SystemSetting()).GetUnitReceive().Value;
    }
  
    
    void Application_End(object sender, EventArgs e) 
    {       
    }
        
    void Application_Error(object sender, EventArgs e) 
    {        
    }

    void Session_Start(object sender, EventArgs e) 
    {
        Application["PageSize"] = (new SystemControl.ClassDB.SystemSetting()).GetPageSize().Value;
        Application["LimitSystemLog"] = 1000;
        Application["ExecutionTime"] = (new SystemControl.ClassDB.SystemSetting()).GetExecutionTime().Value;
        Application["ProjectTime"] = (new SystemControl.ClassDB.SystemSetting()).GetProjectTime().Value;
        Application["UpdatePassword"] = (new SystemControl.ClassDB.SystemSetting()).GetUpdatePassword().Value;
        Application["ExpireNotification"] = (new SystemControl.ClassDB.SystemSetting()).GetExpireNotification().Value;
        Application["UnitSent"] = (new SystemControl.ClassDB.SystemSetting()).GetUnitSent().Value;
        Application["UnitReceive"] = (new SystemControl.ClassDB.SystemSetting()).GetUnitReceive().Value;
    }

    void Session_End(object sender, EventArgs e)
    {       
    }
       
</script>
