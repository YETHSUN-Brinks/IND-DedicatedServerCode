<%@ Page Language="VB" AutoEventWireup="false" CodeFile="EditHO.aspx.vb" Inherits="BASS.EditHO" %>

<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Edit Hand Over Stop</title>
    <link id="Link2" href="../../../Css/Styles.css" type="text/css" runat="server" rel="stylesheet" />
</head>
<body bottommargin="0" rightmargin="0" topmargin="0" leftmargin="0">
    <form id="form1" runat="server">
        <table width="100%" border="0">
            <tr>
                <td colspan="2" class="tableHeaderText" width="100%" align="left" bgcolor="#117fc0">
                    <asp:Label runat="server" ID="lbltitle"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="35%">
                    <span class="normalTextSmallerBold">Stop ID</span>
                </td>
                <td width="65%">
                    <asp:Label ID="lblstopid" runat="server"  CssClass="normalTextSmaller"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="35%">
                    <span class="normalTextSmallerBold">Stop Name</span>
                </td>
                <td width="65%" bgcolor="#eeeeee">
                    <asp:Label ID="lblstopname" runat="server" CssClass="normalTextSmaller"></asp:Label>
                </td>
            </tr>
            <tr>
                <td width="35%">
                    <span class="normalTextSmallerBold">Hand Over Date<font color="red"><b>*</b></font></span>
                </td>
                <td width="65%">
                    <asp:TextBox ID="txthandoverdate" runat="server" CssClass="fr2"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv" Visible="true" runat="server" ControlToValidate="txthandoverdate" ErrorMessage="Please enter Hand Over Date." CssClass="normalTextSmallerBold"  EnableClientScript="true" Display="Dynamic">*</asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator EnableClientScript="true" ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. DD/MM/YYYY" ControlToValidate="txthandoverdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))">*</asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td width="35%">
                    <span class="normalTextSmallerBold">Reason<font color="red"><b>*</b></font></span>
                </td>
                <td width="65%" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlreason"  runat="server" DataTextField="rejectedreason"
                        DataValueField="rejectedreasonid">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="rvreason" Visible="true" EnableClientScript="true" CssClass="normalTextSmallerBold"
                        ControlToValidate="ddlreason" MinimumValue="1" MaximumValue="99999" ErrorMessage="Please select hand over reason." runat="server"
                        Type="Integer" Display="Dynamic">*</asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    &nbsp;
                </td>                
            </tr>
           
            <tr>
                <td width="25%" >
                </td>
                <td width="75%">                
                    <table width="100%" cellpadding="0" cellspacing="0" border="0">
                        <tr>
                            <td width="25%">
                                <input type="submit" id="btnsubmit" runat="server" name="btnsubmit" value="Submit" />
                            </td>
                            <td width="25%">
                                <input type="submit" id="btnsubmitexit" runat="server" name="btnsubmitexit" value="Submit & Exit" />
                            </td>
                            <td width="50%">
                                <input type="button" id="btnclose" runat="server" name="btnclose" value="Close" onclick="javascript:window.close();" />
                            </td>
                        </tr>
                        <tr>
                            <td width="25%"  >
                                <input type="submit" id="btnapprove" runat="server" name="btnapprove" value="Approve" />
                            </td>
                            <td width="75%" colspan="2" >
                                <input type="submit" id="btnapproveexit" runat="server" name="btnapproveexit" value="Approve & Exit" />                                
                            </td>
                            
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lblmessage" CssClass="normalTextSmaller" runat="server"></asp:Label>
                </td>
                
            </tr>
             <tr>
                <td colspan="2" width="100%">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr height="100%">
                <td align="center" colspan="2">
                    <asp:Label ID="lblcr" Text="(c) Copyright Brinks Arya India Pvt. Ltd." Font-Names="arial"
                        Font-Size="Smaller" runat="server"></asp:Label>
                </td>
            </tr>
            
        </table>
    </form>
</body>
</html>
