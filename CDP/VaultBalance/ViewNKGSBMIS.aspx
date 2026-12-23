<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewNKGSBMIS.aspx.vb" Inherits="ViewNKGSBMIS" %>

<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <link id="LINK1" href="~/Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
     <LINK id="LINK2" href="Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
    <title></title>

    <style type="text/css">
         
          body {
              font-size: 8px;
          }
         
           .line {
              height: 15px;
              background-color: rgb(134 196 255 / 67%);
              border-top: 1px solid #0066cc; 
              border-bottom: 1px solid #0066cc;
           }

    </style>



</head>

    <Script type="text/javascript">

        function redirectToCDP() {
            window.location.href = "/cdp/Default.aspx";
        }

       </Script>



<body>
    <form id="form1" runat="server">
     <%--<div>
        <asp:Button ID="btnstopdetail" runat="server" Text="Back To StopDetailReport" />
    </div>--%>
                  <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
      <tr>
          <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
              height="58">
              <table cellspacing="0" cellpadding="0" border="0" width="100%">
                  <tr>
                      <td width="10%" valign="top">
                          <asp:Image runat="server" ID="imglogo"  ImageUrl="~/Images/logo.gif"/>
                      </td>
                      <td width="100%">
                          <table cellspacing="0" cellpadding="0" border="0" width="100%">
                              <tr>
                                  <td width="100%" valign="bottom">
                                      <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                          <tr>
                                              <td width="70%">
                                                  &nbsp;</td>
                                              <td>
                                                  <a href="#" runat="server" id="athelp" title="Help">Help</a></td>
                                              <td>
                                                  <a href="#" title="Contact" runat="server" id="atcontact">Contact</a></td>
                                              <td>
                                                  <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a></td>
                                              <td class="li">
                                                  <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                  </b>
                                              </td>
                                          </tr>
                                      </table>
                                  </td>
                              </tr>
                          </table>
                      </td>
                  </tr>
              </table>
          </td>
      </tr>

 <tr style="font-weight:600;">
    <td class="line" colspan="2" bgcolor="#0066cc" height="1">
       <div style="padding-left: 7px;">
           <span style="cursor:pointer;" onclick="redirectToCDP()" >Home  >> </span>
           <span>NKGSB Daily MIS</span>
       </div>
    </td>
</tr>

<%----%>

       <tr>    <td height="10%">&nbsp; </td></tr>

</table>





    <div>
        <a href="javascript:history.back();" style="cursor: pointer; margin-bottom:15px; display: inline-block; padding: 5px 9px; background-color: #844949; color: #fff; border: 1px solid #aeb7c1; border-radius: 4px; text-decoration: none;">Back</a>
    

        <rsweb:reportviewer runat="server" ID="ReportViewer1" Width="100%" Height="650"
                    ProcessingMode="Remote" ZoomMode="Percent">
        </rsweb:reportviewer>
    </div>
    </form>
</body>
</html>
