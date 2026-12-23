<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="Customer.aspx.cs" Inherits="REPORTS_Customer" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=9.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"
    Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <script src="https://code.jquery.com/jquery-1.12.4.js" type="text/javascript"></script>
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/1.6/jquery.min.js" type="text/javascript"></script>
    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/jquery-ui.min.js" type="text/javascript"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.8/themes/base/jquery-ui.css" rel="Stylesheet" type="text/css" />
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Customer
                Detail Report&nbsp;</font>

                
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
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>

   <table cellspacing="2" cellpadding="0" border="0" width="100%">
            <table cellspacing="2" cellpadding="0" border="0" width="100%">
           <tr>
           
            <td>
                <asp:Label Text="BilltoCustomer" runat="server" CssClass="smlHeading" /> 
               <asp:DropDownList ID="ddlbilltocustomer" runat="server" Width="181px"></asp:DropDownList>
            </td>

            <td>
               <asp:Label ID="Label1" Text="Service Customer" runat="server" CssClass="smlHeading" /> 
               <asp:DropDownList ID="ddlservicecustomer" runat="server" Width="181px"></asp:DropDownList>
            </td>

            <td>                     
            <asp:Label ID="Label2" Text="From DateTime" runat="server" CssClass="smlHeading" /> 
                <asp:TextBox ID="txtfromdate" runat="server" Width="122px"></asp:TextBox>              
            </td>
          
            <td >
              <asp:Label ID="Label3" Text="To DateTime" runat="server" CssClass="smlHeading" /> 
                <asp:TextBox ID="txttodate" runat="server" Width="122px"></asp:TextBox>
            </td>
            
            <td>
               <asp:Label ID="Label4" Text=" Safe " runat="server" CssClass="smlHeading"/> 
                <asp:TextBox ID="txtsafe" runat="server" Width="122px"></asp:TextBox>
            </td>
         
            
           
            <td>
               <asp:Label ID="Label5" Text="Branch Name" runat="server" CssClass="smlHeading"/> 
                 <asp:DropDownList ID="ddlbranchname" runat="server"  Width="181px"></asp:DropDownList>
            </td>
           
        </tr>
                <tr>
              <td>
              <asp:Label ID="Label6" Text="Indigo" runat="server" CssClass="smlHeading"/>
             <asp:DropDownList ID="ddlindigo" runat="server"  Width="181px">
                 <asp:ListItem Value="1">Indigo-TransactionLogs</asp:ListItem>
                 <asp:ListItem Value="2">Indigo-DepositSummary</asp:ListItem>
             </asp:DropDownList>
              </td>
              <td  align="center">
                <asp:Button ID="btnSearch" runat="server" Text="Search" Height="22px" OnClick="btnSearch_Click" />
            </td>
          </tr> 
        <tr>
            <td colspan="10" valign="top" align="left" width="100%">
            </td>
        </tr>
    </table><br />
       
       <tr>
            <td valign="top" align="left" class="ui-accordion"></td>
        </tr>
        <table cellspacing="0" cellpadding="0" border="0" width="100%" >
          
            <tr>
                <td height="1" bgcolor="#000000" valign="top">
                    <%-- <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">--%>
                </td>
            </tr>
            <tr>
                
                        <td height="300" width="80%" valign="top" bgcolor="#ffffff"  style="overflow: scroll">
                            <rsweb:ReportViewer ID="ReportViewer1" runat="server" Width="100%" Height="650px" 
                                ProcessingMode="Remote" ZoomMode="Percent" ShowParameterPrompts="False" 
                                ShowPromptAreaButton="False" ZoomPercent="90">
                            </rsweb:ReportViewer>
                    
                </td>
            </tr>
        </table>
        </table>
</asp:Content>
