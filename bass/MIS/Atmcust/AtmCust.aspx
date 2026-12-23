<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.ATMrpt" CodeFile="AtmCust.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>

<asp:Content runat="server" ContentPlaceHolderID="CPH1" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;MIS<img
                alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Customer
                    Atm Report&nbsp;</font></font>
</asp:Content>
<asp:Content runat="server" ContentPlaceHolderID="CPH2" ID="Content1">

    <script language="javascript">
function CheckTodate()
{

var fromdate=document.getElementById('<%=txtfromdate.ClientID%>')
var todate=document.getElementById('<%=txttodate.ClientID%>')

if(fromdate.value != ""){
if(getdateValidationGT('<%=txtfromdate.ClientID%>','From ')==false){
return false;
}
 
}
if(todate.value != ""){
if(getdateValidationGT('<%=txttodate.ClientID%>','To ')==false){
return false;
}
}
if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		return true;
}

function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				var vC=0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chkbranch') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
								}
				
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Branch')
					return false;
					
				}
							
				if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		//return true;
				}
    </script>

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server">Customerwise ATM Count Report</asp:Label></td>
        </tr>
        <tr>
            <td valign="top" width="100%" colspan="2">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td valign="top" colspan="" width="25%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b></b></font></span>
                        </td>
                        <td width="62%" bgcolor="#eeeeee">
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkbranch"
                                RepeatDirection="Horizontal" DataValueField="branchid" DataTextField="branchname"
                                AutoPostBack="true" RepeatColumns="4">
                            </asp:CheckBoxList></td>
                        <td align="right" valign="top" width="13%">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" AutoPostBack="true"
                                ID="chlallbranch" onClick="javascript:SelectAll(this.checked,this.id,'chkbranch');"
                                Text="Select All" /></td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Customer Name<font color="red"> <b></b></font></span>
                        </td>
                        <td width="62%">
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                                DataValueField="customerid" DataTextField="customername" RepeatColumns="4">
                            </asp:CheckBoxList></td>
                        <td align="right" valign="top" width="13%">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                                Text="Select All" />
                        </td>
                    </tr>
                    <asp:Panel ID="pan" runat="server" Visible="false">
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">From Date<font color="red"> <b></b></font></span>
                            </td>
                            <td valign="top" width="62%" bgcolor="#eeeeee">
                                <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="rfvrundate" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter From date" ControlToValidate="txtfromdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005"
                                        ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="25%">
                                <span class="normalTextSmallerBold">To Date<font color="red"> <b></b></font></span>
                            </td>
                            <td width="62%" valign="top">
                                <asp:TextBox ID="txttodate" runat="server" CssClass="fr2"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="normalTextSmaller"
                                    Display="Dynamic" ErrorMessage="Please enter To date" ControlToValidate="txttodate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                                        ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                        Display="Dynamic" ErrorMessage="Please enter proper date Ex. 01/02/2005" ControlToValidate="txttodate"
                                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                    </asp:Panel>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerbold">
                                <asp:Label ID="lblmodifiedby" runat="server">View In</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                        <td valign="top" bgcolor="#eeeeee" width="62%">
                            <asp:DropDownList ID="ddlview" runat="server" CssClass="fr2">
                                <asp:ListItem>PDF</asp:ListItem>
                                <asp:ListItem>HTML</asp:ListItem>
                                <asp:ListItem>Excel</asp:ListItem>
                            </asp:DropDownList>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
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
            <td width="100%" colspan="2" style="height: 57px">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server"
                                style="width: 92px; height: 24px">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input
                                    id="btnclose" style="width: 92px; height: 24px" accesskey="C" type="button" value="Cancel"
                                    name="btnclose" onclick="cancelme('../../default.aspx');"></td>
                        <td valign="top" align="left">
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="2">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
        </tr>
    </table>
</asp:Content>
