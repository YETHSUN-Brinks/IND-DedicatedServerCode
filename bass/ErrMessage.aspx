<%@ Page Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false" CodeFile="ErrMessage.aspx.vb" Inherits="ErrMessage" title="Untitled Page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
    <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
        
        
      
        <tr>
            <%
                If Session("Message") <> "" Then
                    Dim StrMess() = Split(Session("Message"), ",")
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
            <td align="center" colspan="2">
                <input type="button" id="btnback" name="btnback" value="Back" onclick="javascript:history.back();">
            </td>
        </tr>
        <%--<tr>
            <td colspan="2" width="100%" align="center" bgcolor="#ffffff" width="100%">
                <!--#Include virtual="includes/footer.inc"-->
            </td>
        </tr>--%>
    </table>
</asp:Content>
