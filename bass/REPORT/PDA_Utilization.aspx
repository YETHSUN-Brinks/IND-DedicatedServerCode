<%@ Page Title="" Language="C#" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="true" CodeFile="PDA_Utilization.aspx.cs" Inherits="REPORT_PDA_Utilization" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    &nbsp;&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        title="Home" href="../default.aspx">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Report&nbsp;</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Indent
    </font>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Date:</span></td>
            <td width="65%">

                <asp:TextBox runat="server" ID="txtDate" />
            </td>
        </tr>
        <tr>
            <td width="22%" valign="top">
                <span class="normalTextSmallerBold">Report Type<font color="red"><b>*</b></font></span>
            </td>
            <td width="75%" bgcolor="#eeeeee" colspan="2">
                <%--<asp:RadioButton Text="All India" runat="server" />--%>
               <%-- <asp:RadioButtonList ID="rdbltype" RepeatColumns="5" RepeatDirection="Horizontal" CssClass="normalTextSmallerBold"
                    runat="server" Height="26px" Width="380px">
                    <asp:ListItem Value="0" Selected="False">All India</asp:ListItem>
                    <asp:ListItem Value="1">Region Wise</asp:ListItem>
                    <asp:ListItem Value="2">Branch Wise</asp:ListItem>--%>

                    <%--<asp:ListItem Value="6">Indent Summary routewise</asp:ListItem>
                    <asp:ListItem Value="4">Register</asp:ListItem>
                    <asp:ListItem Value="5">Indent Vault Register</asp:ListItem>   
                    <asp:ListItem Value="7">Indent Vault Register - AtmO wise</asp:ListItem>   --%>
<%--                </asp:RadioButtonList>--%>

                <asp:RadioButton ID="RdnAllIndia"  CssClass="normalTextSmallerBold" GroupName="language" runat="server" Text="All India" />&nbsp;&nbsp;
                <asp:RadioButton ID="RdnLOBWise" GroupName="language" runat="server" Text="LOB Wise" CssClass="normalTextSmallerBold" />&nbsp;
                <asp:RadioButton ID="RdnRegionWise" GroupName="language" runat="server"  CssClass="normalTextSmallerBold" Text="Region Wise" />&nbsp;
                <asp:RadioButton ID="RdnBranchwise" GroupName="language" runat="server" Text="Branch Wise" CssClass="normalTextSmallerBold" /><br />
                


            </td>
        </tr>
    </table>
    <table cellspacing="0" cellpadding="0" width="100%" border="0">
        <tr>
            <td colspan="3"></td>
        </tr>
        <tr>
            <td colspan="3">
                <p>
                    &nbsp;
                </p>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr align="left">
                        <td width="20%"></td>
                        <td width="10%">&nbsp;</td>
                        <td width="73%" align="left">
                            <asp:Button Text="Submit" ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" />
                            &nbsp;&nbsp;
                            <input id="btnclose" accesskey="c" type="button" onclick="cancelme('../Default.aspx');"
                                value="Cancel" runat="server" name="btnclose">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>

