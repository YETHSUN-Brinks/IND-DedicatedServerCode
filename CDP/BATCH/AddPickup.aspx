<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.AddPickup" MasterPageFile="~/MPBASSMain.master"
    CodeFile="AddPickup.aspx.vb" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Pending Pickup&nbsp;
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">

    <script language="JavaScript">
function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				var vC=0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chkPending') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
								}
					if (frm.elements[i].name.indexOf('chkcust') != -1){
							if(frm.elements[i].checked == true) {
									vC++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Pending Stop')
					return false;
					
				}
				else
				if (vC==0)
				{
					
					alert('Please Select atleast One Customer')
					return false;
					
				}
			
				if (Page_ClientValidate() == true){				
			return true;
		}else{
			return false;
		} 
		//return true;
				}
//-->
    </script>

    <table cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server" Text="You are adding Pickup Information"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:Label CssClass="normalTextSmallerBold" ID="lblbranch" runat="server"></asp:Label>
                <asp:Label CssClass="normalTextSmallerBold" ID="lblbranchid" runat="server" Visible="false"></asp:Label>
                <asp:Label CssClass="normalTextSmallerBold" ID="lblcustomerid" runat="server" Visible="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Batch No<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label CssClass="normalTextSmaller" ID="lblbatch" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">From Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:Label CssClass="normalTextSmaller" ID="lblfromdate" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">To Date<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:Label CssClass="normalTextSmaller" ID="lbltodate" Visible="true" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label1" runat="server" Text="Serive Customer"></asp:Label></span><span
                        class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%">
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" AutoPostBack="true"
                                RepeatColumns="2" RepeatDirection="Horizontal" DataTextField="customername" DataValueField="customerid">
                            </asp:CheckBoxList></td>
                        <td align="right" valign="top">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="chk" AutoPostBack="true"
                                onClick="javascript:SelectAll(this.checked,this.id,'chkcust');" Text="Select All" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="Label4" runat="server" Text="Pending Pickup"></asp:Label></span><span
                        class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <table border="0" width="100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="85%" bgcolor="#eeeeee">
                            <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkPending"
                                RepeatDirection="Horizontal" DataTextField="baiplstopid" DataValueField="cdpid"
                                RepeatColumns="2">
                            </asp:CheckBoxList></td>
                        <td align="right" valign="top" bgcolor="#eeeeee">
                            <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkPending');"
                                Text="Select All" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                    DisplayMode="BulletList"></asp:ValidationSummary>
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
                        <td valign="top" align="right" width="20%">
                            <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="right" width="10%">
                            <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                        <td valign="top" align="left" width="30%">
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel" onclick="cancelme('../Batch/Batchlisting.aspx')">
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
            <td width="100%" colspan="2" style="height: 20px">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
