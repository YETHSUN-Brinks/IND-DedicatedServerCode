<%@ Page Language="VB" AutoEventWireup="false" CodeFile="OTCErrorControler.aspx.vb" Inherits="OTC.OTCErrorControler" %>

<%@ Register Assembly="System.Web.Silverlight" Namespace="System.Web.UI.SilverlightControls"
    TagPrefix="asp" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <LINK id="LINK1"  href="~/Css/Styles.css" type="text/css"  runat=server rel="stylesheet">
</head>
<body>
    <form id="form1" runat="server">
    
        <table cellspacing="1" cellpadding="1" width="100%" border="1">
        <tr>
            <asp:Button ID="BtnHome" runat="server" Text="Home" />
        </tr>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">OTC Error Log</asp:Label></td>
        </tr>
        <tr>
            <td colspan="1" align="center" valign="top">                
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>        
                <asp:Silverlight ID="Silverlight2" runat="server" 
                Source="~/ClientBin/OTCErrorControlerSilverlight.xap" Width="1200px" height="580px"  InitParameters = "programmer=Jesse Liberty,title=silverlight geek">                
                </asp:Silverlight>               
            </td>
        </tr>
        <tr>
		    <td align=center>
		    <font face="arial" size="2" color="#000000">(c) Copyright Brinks Arya India Pvt. Ltd. &nbsp;</font>
		    </td>	
        </tr>
    </table>
    
    
    </form>
</body>
</html>


<%--<%@ Page Language="VB" AutoEventWireup="false" MasterPageFile ="~/MPBASSMain.master" CodeFile="OTCErrorControler.aspx.vb" Inherits="OTC.OTCErrorControler" %>
<%@ Register Assembly="System.Web.Silverlight" Namespace="System.Web.UI.SilverlightControls"
    TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
&nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></font> 
</asp:content>

<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <table  Width="1024"  align="center"  Height="690" cellpadding="0" cellspacing="0" border="0">
        <tr>
            <td  Width="1024" Height="695"  valign="top" >
                <asp:ScriptManager ID="ScriptManager2" runat="server">                    
                </asp:ScriptManager>               
                 <asp:Silverlight ID="Silverlight2"   runat="server" Source="~/ClientBin/OTCErrorControlerSilverlight.xap"
                    Width="1024" Height="690" HtmlAccess="Enabled" AutoUpgrade="true"  >
                </asp:Silverlight>              
            </td>
        </tr>
    </table>
</asp:Content> 

--%>

