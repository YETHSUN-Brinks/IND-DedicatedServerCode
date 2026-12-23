<%@ Page Language="VB" AutoEventWireup="true" CodeFile="DelErrMessage.aspx.vb" Inherits="DelErrMessage"
    Title="Untitled Page" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html>
<head>
<title>Error Page</title>
    <meta name="GENERATOR" content="Microsoft Visual Studio.NET 7.0">
    <meta name="CODE_LANGUAGE" content="Visual Basic 7.0">
    <meta name="vs_defaultClientScript" content="JavaScript">
    <meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
    <link rel="stylesheet" type="text/css" href="<%=Application("APPLICATION_PATH")%>/css/styles.css">
</head>
<body topmargin="0" leftmargin="0" rightmargin="0">
    <form id="Message" method="post" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="<%=Application("APPLICATION_PATH")%>/images/top1bg.gif"
                    height="58">
                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td width="10%" align="left">
                                <img src='<%=Application("APPLICATION_PATH")%>/images/logo.gif' height="58" width="80" border="0" />
                            </td>
                            <td width="90%" align="center">
                                <font size="5" color="#ffffff" face="Impact"> Brinks Arya's </font><font size="5" color="#ffffff" face="impact"><i>e</i></font><font size="5" color="#ffffff" face="Impact">&nbsp;Routing</font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
            </tr>
            <tr>
                <td width="100%" colspan="2" height="1" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td colspan="2" valign="top" height="1">
                                &nbsp;&nbsp;</td>
                            <td valign="middle">
                                <font face="arial" size="2"><b>&nbsp;</b></font></td>
                            <td align="right">
                                <font face="arial" size="2" color="#000000">&nbsp;<%=FormatDateTime(Today, DateFormat.LongDate)%></font></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1">
                    <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="6"></td>
            </tr>
            <tr>
                <%
				If Session("Message") <> "" Then
					Dim StrMess() =	Split(Session("Message"),",")
                %>
                <td bgcolor="#ffffcc" align="center">
                    <font class="ErrHeader" color="#ff3300"><b>Problem occurred while processing request</b></font></td>
            </tr>
            <tr>
                <td>
                    <p>
                        &nbsp;</p>
                </td>
            </tr>
            <tr>
                <td align="center" width="100%">
                    <table cellspacing="0" width="80%" cellpadding="0" border="0" bgcolor="#ffffcc">
                        <tr>
                            <td nowrap valign="top">
                                <font face="tahoma" size="2" color="#ff3300"><b>Error Number:</b>&nbsp;&nbsp;&nbsp;</font></td>
                            <td valign="top" align="left">
                                <font face="tahoma" size="2" color="#ff3300">
                                    <%=StrMess(0)%>
                                </font>
                            </td>
                        </tr>
                        <tr>
                            <td nowrap valign="top">
                                <font face="tahoma" size="2" color="#ff3300"><b>Error Cause:</b>&nbsp;&nbsp;&nbsp;</font></td>
                            <td valign="top" align="left">
                                <font face="tahoma" size="2" color="#ff3300">
                                    <%=StrMess(1)%>
                                </font>
                            </td>
                        </tr>
                        <tr bgcolor="#ffffcc">
                            <td nowrap valign="top">
                                <font face="tahoma" size="2" color="#ff3300"><b>Error Description:</b>&nbsp;&nbsp;&nbsp;</font></td>
                            <td valign="top" align="left">
                                <font face="tahoma" size="2" color="#ff3300">
                                    <%=StrMess(2)%>
                                </font>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <font class="head">
                        <%'=Session("Message")%>
                    </font>
                </td>
            </tr>
            <%Else%>
            <tr>
                <td align="center">
                    <font face="verdana" size="3">No Error has been found</font></td>
            </tr>
            <%End If%>
            <tr>
                <td colspan="2">
                    &nbsp;</td>
            </tr>
            <tr>
                <td align="center" colspan="2" >
                    <table cellpadding="0" cellspacing="0" width="100%">
                        <tr>
                            <td width="50%" align="right">
                                <input type="button" id="btnback" runat="server" name="btnback" value="Back" onclick="javascript:history.back();">        
                            </td>
                            <td width="5%">&nbsp;</td>
                            <td width="10%">
                                <input type="button" id="btnclose" runat="server" name="btnclose" value="Close" onclick="javascript:window.close();">            
                            </td>
                            <td width="35%">
                                &nbsp;
                            </td>
                        </tr>
                   </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" width="100%" align="center" bgcolor="#ffffff">
                    <!--#Include virtual="includes/footer.inc"-->
                </td>
            </tr>
        </table>
    </form>
</body>
</html>
