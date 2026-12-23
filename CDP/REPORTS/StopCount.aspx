<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.StopCount" CodeFile="StopCount.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial"
        size="1">&nbsp;<a title="Home" href="../default.aspx">Home</a></font>&nbsp;<img alt=""
            hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;CDP
                Report&nbsp;</font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">
    
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableheaderText" align="left" bgcolor="#117fc0" colspan="3">
                    <asp:Label ID="lbltitle" runat="server" Text="CDP Call Reports"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblbankid" runat="server" Text="Zone"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" colspan="">
                    <table border="0" width="100%" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="85%">
                                <asp:CheckBoxList runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold"
                                    ID="chkzone" RepeatDirection="Horizontal" DataValueField="zoneid" DataTextField="zonename"
                                    RepeatColumns="4">
                                </asp:CheckBoxList></td>
                            <td align="right" valign="top">
                                <asp:CheckBox runat="server" AutoPostBack="true" CssClass="normalTextSmallerbold"
                                    ID="chkallzone" onClick="javascript:SelectAll(this.checked,this.id,'chkzone');"
                                    Text="Select All" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label7" runat="server" Text="Branch"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top" colspan="" bgcolor="#eeeeee">
                    <table border="0" width="100%" cellspacing="0" cellpadding="0">
                        <tr>
                            <td width="85%">
                                <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                    RepeatDirection="Horizontal"  DataValueField="branchid" DataTextField="branchname" AutoPostBack="true"
                                    RepeatColumns="4">
                                </asp:CheckBoxList></td>
                            <td align="right" valign="top">
                                <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true" ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                    Text="Select All" /></td>
                        </tr>
                    </table>
                </td>
            </tr>
               <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label4" runat="server" Text="Customer"></asp:Label></span></td>
                <td valign="top">
                 <table border="0" width="100%" cellspacing="0" cellpadding="0">
                 <tr>
                 <td width="85%">
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                        DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                    </asp:CheckBoxList></td>
                <td align="right" valign="top">
                    <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                        Text="Select All" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                </tr> 
                </table> 
                </td> 
            </tr>
            <%--<tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label4" runat="server" Text="Customer"></asp:Label></span></td>
                <td valign="top">
                 <table border="0" width="100%" cellspacing="0" cellpadding="0">
                 <tr>
                 <td width="85%">
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                        DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                    </asp:CheckBoxList></td>
                <td align="right" valign="top">
                    <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                        Text="Select All" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                </tr> 
                </table> 
                </td> 
            </tr>--%>
           <%-- <tr>
                <td valign="top" align="left" width="189">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label1" runat="server" Text="Counted"></asp:Label></span></td>
                <td style="height: 19px" valign="top">
                <asp:CheckBoxList id="cbcount"    RepeatColumns =2 CssClass ="normalTextSmallerBold" runat=server >
                <asp:ListItem value=1 Selected =True >Yes</asp:ListItem>
                <asp:ListItem value=0 >No</asp:ListItem>
                </asp:CheckBoxList>
                 
                </td>
            </tr>--%>
       <tr>
            <td  valign="top" align="left" width="189">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b></b></font></span></td>
            <td style="height: 19px" valign="top" bgcolor="#eeeeee" >
               <asp:TextBox ID="txtfromdate"  runat="server" CssClass="fr2"></asp:TextBox>
                 <asp:RequiredFieldValidator
                    ID="rfvrundate" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>

        </tr>
          <tr>
            <td  valign="top" align="left" width="189" >
                <span class="normalTextSmallerBold">To Date<font color="red"> <b></b></font></span></td>
            <td style="height: 19px" valign="top" >
               <asp:TextBox ID="txttodate"  runat="server" CssClass="fr2"></asp:TextBox>
                 <asp:RequiredFieldValidator
                    ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                    ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                        ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>

        </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td valign="top">
                    <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                        <asp:ListItem>PDF</asp:ListItem>
                        <asp:ListItem>HTML</asp:ListItem>
                        <asp:ListItem>Excel</asp:ListItem>
                    </asp:DropDownList>
            </tr>
            <tr>
                <td colspan="2">
                   <asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
										DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"></asp:validationsummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font></td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="24%">
                                &nbsp;</td>
                            <td valign="top" align="left">
                                <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                    style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                        id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                        name="btnclose" onclick="cancelme('../default.aspx');"></td>
                            <td valign="top" align="left">
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span></td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;
                    &nbsp; <span class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
            </tr>
        </tbody>
    </table>
</asp:Content>
