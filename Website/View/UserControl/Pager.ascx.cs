using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class View_UserControl_Pager : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public void ShowPages(string pageCurrent, int CountRecord, string firstPage, string pageFormat)
    {
        int page = Convert.ToInt32(pageCurrent);
        int howManyPage = (int)Math.Ceiling(CountRecord / (double)Convert.ToInt32(Application["PageSize"]));
        pnPager.Visible = false;
        string kq = "";
        if (howManyPage > 1)
        {
            int start = page - 4;
            int end = page + 4;
            if (end > howManyPage)
            {
                end = howManyPage;
                start = howManyPage - 9;
            }
            if (start < 1)
            {
                start = 1;
                end = 9;
            }

            if (start != 1)
                kq += "<li class=\"paginate_button\"><a href='" + firstPage + "'><i class=\"fa fa-angle-double-left\" aria-hidden=\"true\"></i></a></li>";

            for (int i = start; i <= end; i++)
            {
                if (i < 1)
                    i++;
                else if (i > howManyPage)
                    break;
                else
                {
                    if (i == page)
                        kq += "<li class=\"paginate_button active\"><span>" + i + "</span></li>";
                    else if (i == 1)
                    {
                        kq += "<li class=\"paginate_button\"><a href='" + firstPage + "'>" + i + "</a></li>";
                    }
                    else
                        kq += "<li class=\"paginate_button\"><a href='" + String.Format(pageFormat, i) + "'>" + i + "</a></li>";
                }
            }
            if (end < howManyPage)
                kq += "<li class=\"paginate_button\"><a href='" + String.Format(pageFormat, howManyPage) + "'><i class=\"fa fa-angle-double-right\" aria-hidden=\"true\"></i></a></li>";

            pnPager.Visible = true;
        }
        ltrPaging.Text = kq;
    }
}