<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.StopHandover" CodeFile="StopHandover.aspx.vb" MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="Content2" runat="server"> 
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stop HandOver/TakeOver<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Handed Over Approval</font> 
                
                
                
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
<script language="JavaScript">
function ValidationCheck(){
				var frm = document.forms[0];
				var vCount = 0;
				for (i=0; i<frm.length; i++){
					if (frm.elements[i].name.indexOf('chkcust') != -1){
							if(frm.elements[i].checked == true) {
									vCount++;
								}
						} 
					
					}
					
				if (vCount==0)
				{
					
					alert('Please Select atleast One Stop')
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

    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlbranch" runat="server" AutoPostBack="True" DataValueField="branchid"
                    DataTextField="branchname" CssClass="fr2">
                </asp:DropDownList>
                <asp:RangeValidator ID="rangeddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Branch name" MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbranch"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblbranch"    Visible=true runat =server  ></asp:Label>    
                    </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbank" runat="server" AutoPostBack="True" DataValueField="customerid"
                    DataTextField="customername" CssClass="fr2">
                </asp:DropDownList> 
                <asp:RangeValidator ID="Rangeddlbank" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Customer " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlbank"></asp:RangeValidator>
                     <asp:Label CssClass="normalTextBigBold" ID="lblcustname" Visible=true runat =server  ></asp:Label> 
                    </td>
        </tr>
      
        <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label4" runat="server" Text="Stops"></asp:Label></span><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <span class="normalTextSmallerBold"><font color =red >(Stop Name-TO Date-Last Pickup)</font> </span></td>
                <td valign="top">
                 <table border="0" width="100%" cellspacing="0" cellpadding="0">
                 <tr>
                 <td width="85%">
                
                    <asp:CheckBoxList runat="server" CssClass="normalTextSmallerbold" ID="chkcust" RepeatDirection="Horizontal"
                        DataValueField="stopid" DataTextField="stopname" RepeatColumns="2">
                    </asp:CheckBoxList> </td>
                <td align="right" valign="top">
                    <asp:CheckBox runat="server" CssClass="normalTextSmallerbold" ID="CheckBox1" onClick="javascript:SelectAll(this.checked,this.id,'chkcust');"
                        Text="Select All" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                </tr> 
                </table> 
                </td> 
            </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Handed Over Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox> 
                <asp:Label CssClass="normalTextBigBold" ID="lbltodate" Visible=false runat =server  ></asp:Label> 
                <span class="normalTextSmallerBold"><font color =red >(dd/mm/yyyy)</font> </span>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator26" runat="server" Display="Dynamic"
                    ErrorMessage="Please enter ATM handed Over Date" ControlToValidate="txtstatusdate"
                    CssClass="normalTextSmaller"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rgtxtstatusdate" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter proper ATM Handed Over date Ex. 01/02/2006"
                    ControlToValidate="txtstatusdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator></td>
        </tr>
       <%-- <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Reason <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmreason" runat="server" DataValueField="reasonid" DataTextField="reason"
                    CssClass="fr2">
                </asp:DropDownList> <a href="javascript:GetUrl('../areason/editatmReason.aspx?flg=3&amp;su=')">
                    <img alt="Add New AtmReason" src="../../../images/new.gif" id="imgatm" runat="server"
                        border="0"></a>
                <asp:RangeValidator ID="rangeatmreason" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Select Atm Reason " MaximumValue="9999999"
                    MinimumValue="1" ControlToValidate="ddlatmreason"></asp:RangeValidator>
                    <asp:Label CssClass="normalTextBigBold" ID="lblatmreason" Visible=true runat =server  ></asp:Label> 
                    <asp:Label CssClass="normalTextBigBold" ID="lblreasonid" Visible=false runat =server  ></asp:Label> 
                    </td>
        </tr>--%>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" >
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine"
                    Width="320" Rows="4"></asp:TextBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Added By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Added On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" >
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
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
                           
                            <input accesskey="c" id="btnclose" runat="server" type="button" value="Cancel">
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;</td>
        </tr>
        <tr>
            <td width="100%" colspan="2" style="height: 20px">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
        <td class="normalTextSmaller" align="center" colspan="2">
        <asp:Label ID="lbhf" runat="server" EnableViewState="False"></asp:Label>
        </td>
        </tr>
        <div id=div1 runat =server visible =false>
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="7">
                
                <asp:Label ID="Label1" runat="server" Text="Result of Stops "></asp:Label>
            </td>                
        </tr>
         <tr>
            <td valign="top" bgcolor="#ffffff" height="2" colspan="7">
                <img height="0" src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0"></td>
         </tr>
        <tr   bgcolor="#eeeeee" Class="grid-header">
            <td>
                <asp:Label runat="server"  ID="lblbr" Text="Stop Name"></asp:Label>
                
            </td>
            <td >
                <asp:Label runat="server"  ID="lblpi" Text="Pickup date"></asp:Label> &nbsp;&nbsp;&nbsp;
                <asp:Label runat="server"  ID="Label2" Text="Remarks"></asp:Label>
            </td>
              <%--<td align =left>
                <asp:Label runat="server"  ID="Label2" Text="Remarks"></asp:Label>
            </td>--%>
               
            </tr> 
           </div>
        <tr>
            <td  width="100%" colspan="2">
          
                  <asp:PlaceHolder runat=server ID="plstops"></asp:PlaceHolder> 
            </td>
        </tr>
    </table>
</asp:Content>
