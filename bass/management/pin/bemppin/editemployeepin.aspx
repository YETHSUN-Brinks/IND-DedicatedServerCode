<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.Editemployeepin"  MasterPageFile ="~/MPBASSMain.master"CodeFile="EditEmployeePin.aspx.vb" %>
<asp:Content ID="Content1"  runat=server ContentPlaceHolderID="CPH1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="/../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Security<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Pin Access<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Edit Emp Pin Allocation</font></asp:Content>
<asp:Content ID="Content2"  runat=server ContentPlaceHolderID="CPH2">



	<script language=javascript>
<!--
function pincheck()
{
   
	if (document.all.ctl00_CPH2_txtpin1.value=="")
	{
	 alert("Please Enter Pin1 value")
	 return false;
	}
	if (document.all.ctl00_CPH2_txtpin2.value=="")
	{
	alert("Please Enter Pin2 Value")
	return false;
	}
	if (document.all.ctl00_CPH2_txtpin3.value=="")
	{
	alert("Please Enter Pin3 Value")
	return false;
	}
	
	if(document.all.ctl00_CPH2_ddllock.value != 2)
	{
		//alert("done")
	 if (document.all.ctl00_CPH2_txtpin4.value == "")
	 {
		alert("Plsese Enter Pin4 Value")
		return false;
	 }
    }
    if(document.all.ctl00_CPH2_ddllock.value == 4)
	{
		//alert("done")
	 if (document.all.ctl00_CPH2_txtpin5.value == "")
	 {
		alert("Plsese Enter Pin5 Value")
		return false;
	 }
	}
	
 if(Page_ClientValidate()== true)
	{
	 //alert("true");
	 return true;
	}
	else
	{
	 //alert("fal");
	 return false;
	}
}

function gen()
{
  document.all.ctl00_CPH2_txtpin1.value = Math.round(Math.random()*100);
  document.all.ctl00_CPH2_txtpin2.value = Math.round(Math.random()*100);
  document.all.ctl00_CPH2_txtpin3.value = Math.round(Math.random()*100);
    if(document.all.ctl00_CPH2_ddllock.value != 2)
	{
	document.all.ctl00_CPH2_txtpin4.value = Math.round(Math.random()*100);
    }
    if(document.all.ctl00_CPH2_ddllock.value == 4)
	{
	document.all.ctl00_CPH2_txtpin5.value = Math.round(Math.random()*100);
    }
  
}

 function mhcheck()
 {
               document.getElementById('ctl00_CPH2_lblpin5').style.visibility = 'hidden';
               document.getElementById('ctl00_CPH2_txtpin5').style.visibility = 'hidden';
               var z = document.all.ctl00_CPH2_ddllock.value;   
               if (z == 2)
               {
                document.getElementById('ctl00_CPH2_lblpin4').style.visibility = 'hidden';
                document.getElementById('ctl00_CPH2_txtpin4').style.visibility = 'hidden';
                }
                else if (z == 4)
                {
                document.getElementById('ctl00_CPH2_lblpin5').style.visibility = 'visible';
                document.getElementById('ctl00_CPH2_txtpin5').style.visibility = 'visible';
                document.getElementById('ctl00_CPH2_lblpin4').style.visibility = 'visible';
                document.getElementById('ctl00_CPH2_txtpin4').style.visibility = 'visible';
                }
                else
                {
                document.getElementById('ctl00_CPH2_lblpin4').style.visibility = 'visible';
                document.getElementById('ctl00_CPH2_txtpin4').style.visibility = 'visible';
                document.getElementById('ctl00_CPH2_lblpin5').style.visibility = 'hidden';
                document.getElementById('ctl00_CPH2_txtpin5').style.visibility = 'hidden';
                }
	
 }



        //function mhcheck() {
        //    var z = document.all.ctl00_CPH2_ddllock.value;
        //    if (z == 2) {
        //        document.getElementById('ctl00_CPH2_lblpin4').style.visibility = 'hidden';
        //        document.getElementById('ctl00_CPH2_txtpin4').style.visibility = 'hidden';
        //    }
        //    else {
        //        document.getElementById('ctl00_CPH2_lblpin4').style.visibility = 'visible';
        //        document.getElementById('ctl00_CPH2_txtpin4').style.visibility = 'visible';
        //    }

        //}

//-->
</script>

			<table class="tan-border" cellSpacing="1" cellPadding="1" width="100%" border="0">
							
								<tr>
									<td class="tableHeaderText" align="left" bgColor="#117fc0" colSpan="2"><asp:label id="lbltitle" Runat="server"></asp:label></td>
								</tr>
							<tr>
								<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Branch <font color="red">
											<b>*</b></font></span></td>
								<td vAlign="top" ><asp:dropdownlist id="ddlBranch" Runat="server" CssClass="fr2" DataValueField="Branchid" AutoPostBack=True  DataTextField="Branchname" ></asp:dropdownlist>&nbsp;<A href="javascript:GetUrl('../../branch/branch/editBranch.aspx?flg=3&amp;su=')"><IMG alt="Add New Branch" src="../../../images/new.gif" border="0"></A>
									<asp:rangevalidator id="RngddlBranch" Runat="server"  ControlToValidate="ddlBranch" MinimumValue="1" MaximumValue="999999" ErrorMessage="Please select Branch " Type="integer" Display="Dynamic" CssClass="normalTextSmaller"></asp:rangevalidator></td>
							</tr>	
				<tr>
									<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Employee Name<font color="red">
												<b>*</b></font></span>
									</td>
									<td vAlign="top" bgColor="#eeeeee">
										<asp:dropdownlist id="ddlfname" DataTextField="fname" DataValueField="employeeid" Runat="server" CssClass="fr2"></asp:dropdownlist>&nbsp;<a href="javascript:GetUrl('../../branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')"><img src="../../../images/new.gif" border="0" alt="Add New Employee"></a>
										<asp:rangevalidator id="rvddlfname" runat="server" MinimumValue="1" MaximumValue="9999999" cssclass="normalTextSmaller"
											Display="Dynamic" ErrorMessage="Please Select Employee." ControlToValidate="ddlfname"></asp:rangevalidator>
									</td>
								</tr>
								
								<tr>
								<td>
								    <asp:Label Runat=server text = "Lock Type" CssClass="normaltextsmallerbold"></asp:Label><font color="red" class="normaltextsmallerbold">
											<b>*</b></font>
								</td>
								<td>
									<asp:DropDownList Runat=server ID="ddllock" DataTextField = "locktypename" DataValueField= "locktypeid"></asp:DropDownList>
									<asp:RangeValidator Runat=server MaximumValue=999999 MinimumValue=1 Type=Integer ErrorMessage="Please Select lock type" ControlToValidate="ddllock" CssClass="normaltextsmaller"></asp:RangeValidator>
								</td>
								</tr>
								
								<tr>
									<td >
										<asp:Label Runat=server text="Pin" CssClass="normaltextsmallerbold"></asp:Label>
									</td>
									<td bgColor="#eeeeee">
										<font class="normaltextsmallerbold">pin1</font>&nbsp;<asp:TextBox CssClass="fr5" Runat=server ID="txtpin1" MaxLength=4 Width="35"></asp:TextBox>&nbsp;&nbsp;<font class="normaltextsmallerbold">pin2</font>&nbsp;<asp:TextBox CssClass="fr5" Runat=server ID="txtpin2" Width="35" MaxLength=4></asp:TextBox>&nbsp;&nbsp;<font class="normaltextsmallerbold">pin3</font>&nbsp;<asp:TextBox Runat=server CssClass="fr5" ID="txtpin3" MaxLength=4 Width="35"></asp:TextBox>&nbsp;&nbsp;<asp:Label Runat=server text="pin4" ID="lblpin4"  CssClass="normaltextsmallerbold"></asp:Label>&nbsp;<asp:TextBox CssClass="fr5" Runat=server MaxLength=4 ID="txtpin4" Width="35"></asp:TextBox>&nbsp;&nbsp;<asp:Label Runat=server text="pin5" ID="lblpin5"  CssClass="normaltextsmallerbold"></asp:Label>&nbsp;<asp:TextBox CssClass="fr5" Runat=server MaxLength=4 ID="txtpin5" Width="35" ></asp:TextBox>&nbsp;&nbsp;<input type=button value="Generate" onclick= "gen()">
									</td>
								</tr>
				<tr>
				<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">KeyPad<font color="red"><b></b></font></span>
								</td>
								<td vAlign="top"><asp:textbox id="txtkeypad" Runat="server" CssClass="fr2" MaxLength="9" ></asp:textbox>								
								<asp:RangeValidator ID="Rangevalidator1" ControlToValidate="txtkeypad" Runat =server MinimumValue =0 MaximumValue =999999999 Type =Integer CssClass="normalTextSmaller" ErrorMessage ="Please enter valid KeyPad " Display =Dynamic ></asp:RangeValidator> 
								</td>
							</tr>
				<tr>
					<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerBold">Remarks</span></td>
					<td vAlign="top" bgColor="#eeeeee" >
						<asp:textbox id="txtremarks" Runat="server" TextMode=MultiLine CssClass="fr2" MaxLength="250" Width="320px" Rows =4></asp:textbox>
					</td>
				</tr>
				<tr>
					<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedby" Runat="server">Added By</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
					<td vAlign="top" ><asp:textbox id="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
				</tr>
				<tr>
					<td vAlign="top" align="left" width="25%"><span class="normalTextSmallerbold"><asp:label id="lblmodifiedon" Runat="server">Added On</asp:label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
					<td vAlign="top" bgColor="#eeeeee" ><asp:textbox id="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:textbox></td>
				</tr>
				<tr>
					<td colSpan="2"><asp:validationsummary id="vsholdcode" Runat="server" CssClass="normalTextSmaller" EnableClientScript="True"
							ShowSummary="True" HeaderText="We have found following Errors" DisplayMode="BulletList"></asp:validationsummary></td>
				</tr>
				<tr>
					<td colSpan="2"><font color="red"><asp:label id="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" text="Please select Vendor Name"
								Visible="False"></asp:label></font></td>
				</tr>
				<tr>
					<td colSpan="2"><font color="red"><asp:label id="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" text="Please select Product Name"
								Visible="False"></asp:label></font></td>
				</tr>
				<tr>
					<td width="100%" colSpan="2">
						<table cellSpacing="2" cellPadding="3" width="100%" border="0">
										<tr>
											<td width="25%">&nbsp;</td>
											<td vAlign="top" align="left" width="8%"><input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server" accesskey="s"></td>
											<td vAlign="top" align="left" width="15%"><input id="lbSave" type="submit" value="Submit &amp; Exit" name="lbSave" runat="server" Accesskey="e"></td>
											<td vAlign="top" align="left" width="10%"><input id=btnclose runat="server"  type="button" value="Cancel" accesskey="c">
											<td width="42%"></td>
										</tr>
									</table>											

					</td>
				</tr>
				<tr>
					<td class="normalTextSmaller" align="center" colSpan="2"><asp:label id="lblmessage" Runat="server" EnableViewState="False"></asp:label></td>
				</tr>
				<tr>
					<td vAlign="top" colSpan="2" ><span class="normalTextSmaller"><font color="red"><b>*</b></font>
							are required fields</span>&nbsp;</td>
				</tr>
				<tr>
					<td align="center" width="100%" colSpan="2"><!--#Include virtual="../../../includes/hotkeyedit.inc"--></td>
				</tr>
			</TABLE>
		</asp:Content>	