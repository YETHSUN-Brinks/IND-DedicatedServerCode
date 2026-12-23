<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="Depositesummary.aspx.vb" Inherits="REPORTS_BNAReport_Depositesummary" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
<script src="http://ajax.googleapis.com/ajax/libs/jquery/1.6/jquery.min.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js"
        type="text/javascript"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css"
        rel="Stylesheet" type="text/css" />
    <script type="text/javascript">
        $(function () {
            $("[id$=txtfromdate]").datepicker({
                dateFormat: 'yy-mm-dd'

                //                showOn: 'button',
                //                buttonImageOnly: true,
                //                buttonImage: 'http://jqueryui.com/demos/datepicker/images/calendar.gif'
            });
            $("[id$=txttodate]").datepicker({
                dateFormat: 'yy-mm-dd'


            });
        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
<asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <%--<table cellspacing="0" width="100%" bgcolor="#ffffff" border="0">
        <tr width="100%">
            <td colspan="2" bgcolor="#8caee1" align="left" valign="top">
                <img alt="" hspace="0" src="Images/arrow1.gif" border="0" /><font face="arial" size="2">&nbsp;<a
                    href="SummaryReport.aspx" title="Home" style="text-decoration: none; color: #000000;">Summary</a></font>
                &nbsp;
               
            </td>
        </tr>
    </table>--%>
    <table cellspacing="2" cellpadding="0" border="0" width="100%">
        <table cellspacing="2" cellpadding="0" border="0" width="100%">
            <tr>
                <td align="center" class="smlheading">
                    <asp:Label ID="Label5" runat="server" Text="Branch :"></asp:Label>
                </td>
                <td>
                    <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" Width="149px" />
<asp:Label ID="Label6" runat="server" ForeColor="Red"></asp:Label>
                </td>
                <td align="center" class="smlheading">
                    <asp:Label ID="Label3" runat="server" Text="Safe :"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtsafe" runat="server" Width="100px"></asp:TextBox>
                </td>
                <td align="center" class="smlheading">
                    <asp:Label ID="Label4" runat="server" Text="TransId :" ></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtactivityby" runat="server" Width="149px" ></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td align="center" class="smlheading">
                    <asp:Label ID="Label1" runat="server" Text="From DateTime :"></asp:Label>
                </td>
                <td style="width: 148px">
                    <asp:TextBox ID="txtfromdate" runat="server" Width="80px"></asp:TextBox>
                    <asp:TextBox ID="txtfromtime" runat="server" Width="80px">00:00:00</asp:TextBox>
                </td>
                <td align="center" class="smlheading">
                    <asp:Label ID="Label2" runat="server" Text="To DateTime :"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txttodate" runat="server" Width="80px"></asp:TextBox>
                    <asp:TextBox ID="txttotime" runat="server" Width="80px">23:59:59</asp:TextBox>
                </td>
                <td>
                 <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
  
                  </td>
                 <td>
                  <%--  <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />--%>
                </td>
            </tr>
            <%-- <tr>
            
            <td align="center" class="smlheading">
                <asp:Label ID="Label1" runat="server" Text="From DateTime :"></asp:Label> 
            </td>
            
            <td style="width: 148px" >
                <asp:TextBox ID="txtfromdate" runat="server" Width="80px"></asp:TextBox>
                <asp:TextBox ID="txtfromtime" runat="server" Width="80px">00:00:00</asp:TextBox>
            </td>
            <td align="center" class="smlheading">
                <asp:Label ID="Label2" runat="server" Text="To DateTime :"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txttodate" runat="server" Width="80px"></asp:TextBox>
                <asp:TextBox ID="txttotime" runat="server" Width="80px">23:59:59</asp:TextBox>
            </td>
            <td align="center" class="smlheading" >
                <asp:Label ID="Label3" runat="server" Text="Safe :"></asp:Label>
            </td>
            <td >
                <asp:TextBox ID="txtsafe" runat="server" Width="100px"></asp:TextBox>
            </td>
            <td  align="center" class="smlheading">
                <asp:Label ID="Label4" runat="server" Text="TransId :"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="txtactivityby" runat="server" Width="149px"></asp:TextBox>
            </td>
            
        </tr>
        <tr>
            <td  align="center" class="smlheading">
                <asp:Label ID="Label5" runat="server" Text="Branch :"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" Width="149px" />
            </td>
            <td>
                <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
            </td>
        </tr>--%>
        </table>
        <br />
        <%--<tr>
            <td align="center" class="smlheading" valign="top" width="100%">
                Safe :
                <asp:TextBox ID="txtsafe" runat="server" Width="149px"></asp:TextBox>
                &nbsp;&nbsp;
                <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
            </td>
        </tr>--%>
        <tr>
            <td valign="top" align="left" width="100%">
            </td>
        </tr>
        <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
            <%-- <tr>
                <td align="center" valign="middle" bgcolor="#ffffff">
                   
                    <asp:Label ID="lblTitleParentGriddayendprocess" Style="margin-left: 20px; font-weight: bold"
                        runat="server" Text="Summary" ForeColor="Black"></asp:Label>
                </td>
            </tr>--%>
            <tr>
                <td height="1" bgcolor="#000000" valign="top">
                    <%-- <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
                </td>
            </tr>
            <tr>
                <td height="300" width="80%" valign="top" bgcolor="#ffffff" style="overflow: scroll">
                    <%-- <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="800px" Height="650px" 
                                ProcessingMode="Remote" ZoomMode="Percent" ShowParameterPrompts="False" 
                                ShowPromptAreaButton="False" ZoomPercent="90">
                            </rsweb:ReportViewer>--%>
                    <%--<rsweb:ReportViewer ID="rptsum" runat="server" Width="800px" Height="650px" 
                                 ZoomPercent="90">
                            </rsweb:ReportViewer>--%>
                    <rsweb:ReportViewer ID="rptsum" runat="server" Width="100%" Height="600px" ProcessingMode="Remote"
                        ZoomMode="Percent">
                    </rsweb:ReportViewer>
                </td>
            </tr>
        </table>
    </table>
</asp:Content>

