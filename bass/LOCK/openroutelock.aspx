<%@ Page Language="vb" AutoEventWireup="false"  MasterPageFile ="~/MPBASSMain.master" Inherits="BASS.OpenRouteLock" CodeFile="OpenRouteLock.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" Runat="Server">
    &nbsp;&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Lock&nbsp;<IMG alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"></font> 
								
								
</asp:content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" Runat="Server">
<style type="text/css">
        .Background {
            background-color: Black;
            filter: alpha(opacity=90);
        }

        .Popup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 1000px;
            height: 450px;
        }

        .lbl {
            font-size: 16px;
            font-style: italic;
            font-weight: bold;
        }
    </style>

		<script language="javascript">
<!--
		    function validateForm() {


		        if (CheckCBLATM('cblshift', "Please Select atleast one Shift") == false) {
		            return false;
		        }

		        if (CheckCBLATM('cblbranch', "Please Select atleast one Branch") == false) {
		            return false;
		        }

		        if (CheckCBLATM('cblroute', "Please Select atleast one Run No.") == false) {
		            return false;
		        }

		        if (CheckCBLATM('cblatm', "Please Select atleast one Atm ID") == false) {
		            return false;
		        }

		        var pvalue = document.all.ctl00_CPH2_checkprocess.value

		        if (pvalue == "P") {
		            alert("Please wait first query in process");
		            return false;
		        }
		        else {
		            document.all.ctl00_CPH2_checkprocess.value = "P"
		            document.all.ctl00_CPH2_lbsubmit.value = "Query in process"
		            return true;
		        }

		    }

function openWindow(serverid,id)
		{
		    window.open("displayatmmsg.aspx?sid=" + serverid + "&id=" + id, '', 'top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=750,height=410;');
				 return false;
				
		}
		
function openLockWindow()
		{
				 window.open("displaylockstatus.aspx",'','top=190,left=70,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=900,height=500;');
				 return false;

	}

	function openMHWindow(serverid, id) {
	    window.open("MHdisplayatmmsg.aspx?sid=" + serverid + "&id=" + id, '', 'top=175,left=170,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=750,height=410;');
	    return false;

	}



//-->
        </script>

<table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="3">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td></td>
            <td></td>
        </tr>
        <tr>

            <td valign="top" align="left" style="width: 15%"><span class="normalTextSmallerBold">Run Date<font color="red"><b>*</b></font></span></td>
            <td valign="top" align="left" colspan="2">
                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                &nbsp;&nbsp;
				 <asp:LinkButton ID="lblockstatus" runat="server" Text="View Lock Status"></asp:LinkButton>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                  <asp:Label ID="lblLockToBeOpenMH" runat="server" Text="MH Lock Sent For Open:" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:LinkButton ID="LinkButtonLockToBeOpenMH" runat="server" CssClass="normalTextSmallerBold" Text="0"></asp:LinkButton>
                &nbsp;
                  <asp:Label ID="LabelErrorLockToBeOpenMH" runat="server" Text="MH Error Lock To be Open:" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:LinkButton ID="LinkButtonErrorLockToBeOpenMH" runat="server" CssClass="normalTextSmallerBold" Text="0" PostBackUrl="~/LOCK/OTCErrorControler.aspx"></asp:LinkButton>

            </td>

        </tr>



        <tr>
            <td valign="top" align="left" width="15%" style="height: 23px"><span class="normalTextSmallerBold">Lock Type <font color="red">
                <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee" width="75%" style="height: 23px">
                <asp:RadioButton ID="rdomh" AutoPostBack="true" CssClass="normalTextSmallerBold" Text="MH" runat="server" GroupName="Lock" />&nbsp;
                                                    <asp:RadioButton ID="rdosng" AutoPostBack="true" Text="SNG" CssClass="normalTextSmallerBold" runat="server" GroupName="Lock" />&nbsp;
                                                    <asp:RadioButton ID="rdoperto" AutoPostBack="true" Text="PERTO" CssClass="normalTextSmallerBold" runat="server" GroupName="Lock" />&nbsp;   
                <asp:RadioButton ID="rdoall" Text="All" AutoPostBack="true" runat="server" GroupName="Lock" Checked="true" CssClass="normalTextSmallerBold" />&nbsp;&nbsp;&nbsp;
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Label ID="lblLockToBeOpen" runat="server" Text="SNG Lock Sent For Open:" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:LinkButton ID="LinkButtonLockToBeOpen" runat="server" CssClass="normalTextSmallerBold" Text="0"></asp:LinkButton>
                &nbsp;&nbsp;<asp:Label ID="LabelErrorLockToBeOpen" runat="server" Text="SNG Error Lock To be Open:" CssClass="normalTextSmallerBold"></asp:Label>
                <asp:LinkButton ID="LinkButtonErrorLockToBeOpen" runat="server" CssClass="normalTextSmallerBold" Text="0" PostBackUrl="~/LOCK/OTCErrorControler.aspx"></asp:LinkButton>


            </td>
            <td valign="top" align="left" bgcolor="#eeeeee" width="10%" style="height: 23px">&nbsp; &nbsp;&nbsp;&nbsp;
                                  
								
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%"><span class="normalTextSmallerBold">Shift <font color="red">
                <b>*</b></font></span></td>
            <td valign="top" width="auto">
                <table>
                    <tr>
                        <td>
                            <asp:CheckBoxList ID="cblshift" runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
                                AutoPostBack="True">
                                <asp:ListItem Value="1">01</asp:ListItem>
                                <asp:ListItem Value="2">02</asp:ListItem>
                            </asp:CheckBoxList></td>
                        <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblLockToBeOpenPerto" runat="server" Text="Perto Lock Sent For Open:" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:LinkButton ID="LinkButtonLockToBeOpenPerto" runat="server" CssClass="normalTextSmallerBold" Text="0"></asp:LinkButton>
                        </td>
                        <td>&nbsp;
                            <asp:Label ID="LabelErrorLockToBeOpenPerto" runat="server" Text="Perto Error Lock To be Open:" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:LinkButton ID="LinkButtonErrorLockToBeOpenPerto" runat="server" CssClass="normalTextSmallerBold" Text="0"></asp:LinkButton>

                        </td>
                    </tr>
                </table>

                <td valign="top" align="left" width="10%">
                    <asp:CheckBox ID="cbshift" Visible="True" onclick="javascript: return SelectAll (this.checked, this.id,'cblshift');"
                        runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All"></asp:CheckBox>
                </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <asp:Label ID="lblbranch" CssClass="normalTextSmallerBold" Text="Branch" Visible="False" runat="server"></asp:Label>
            </td>
            <td valign="top" width="60%" bgcolor="#eeeeee">
                <asp:CheckBoxList ID="cblbranch" runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
                    AutoPostBack="True" DataTextField="cashbranchname" DataValueField="branchid">
                </asp:CheckBoxList></td>
            <td valign="top" align="left" width="15%" bgcolor="#eeeeee">
                <asp:CheckBox ID="CheckAll" Visible="False" onclick="javascript: return SelectAll (this.checked, this.id,'cblbranch');"
                    runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <asp:Label ID="lblrun" runat="server" CssClass="normalTextSmallerBold" Text="Run No" Visible="False"></asp:Label></td>
            <td valign="top">
                <div id="divroute" runat="server">
                    <asp:CheckBoxList ID="cblroute" runat="server" CssClass="normalTextSmallerBold" RepeatColumns="5"
                        DataTextField="runno" DataValueField="routeid" AutoPostBack="True" Visible="False">
                    </asp:CheckBoxList>
                </div>
            </td>
            <td valign="top" align="left" width="15%">
                <asp:CheckBox ID="cbroute" onclick="javascript: return SelectAll (this.checked, this.id,'cblroute');"
                    runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All" Visible="False"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <asp:Label ID="lblatm" runat="server" CssClass="normalTextSmallerBold" Text="Atm Id" Visible="False"></asp:Label></td>
            <td valign="top" bgcolor="#eeeeee">

                <asp:DataList ID="dlatm" Visible="False" DataKeyField="atmid" RepeatColumns="5"
                    runat="server" ShowHeader="False" ShowFooter="False" CaptionAlign="Top">
                    <ItemTemplate>
                        <asp:Label ID="lblgan" runat="server" Visible="False" Text='<%# DataBinder.Eval(Container,"DataItem.atmid")%>'>
                        </asp:Label>
                        <asp:Label ID="lbllockid" runat="server" Visible="False" Text='<%# DataBinder.Eval(Container,"DataItem.upperlocktypeid")%>'>
                        </asp:Label>
                        <asp:CheckBox ID="cbatm1" runat="server"></asp:CheckBox>
                        <asp:Label ID="lbgan" CssClass="normalTextSmallerBold" runat="server" Text='<%#DataBinder.Eval(Container,"DataItem.atmnumber")%>' CommandName='select'>
                        </asp:Label>
                    </ItemTemplate>
                </asp:DataList>

            </td>
            <td valign="top" align="left" width="15%" bgcolor="#eeeeee">
                <asp:CheckBox ID="cbatm" onclick="javascript: return SelectAll (this.checked, this.id,'cbatm1');"
                    runat="server" CssClass="normalTextSmallerBold" ForeColor="#3366ff" Text="Select All" Visible="False"></asp:CheckBox>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="15%">
                <asp:Label ID="lblhrs" Visible="True" runat="server" CssClass="normalTextSmallerBold" Text="Hour Limit"></asp:Label>
                <span class="normalTextSmallerBold"><font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:DropDownList ID="ddlhrs" Width="75px" CssClass="fr2" runat="server" Visible="True">
                    <asp:ListItem Value="4">4</asp:ListItem>
                    <asp:ListItem Value="8">8</asp:ListItem>
                    <asp:ListItem Value="12">12</asp:ListItem>
                    <asp:ListItem Value="24" Selected="True">24</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td valign="top" align="left" width="15%"></td>
        </tr>
        <tr>
            <td>&nbsp;</td>
            <td>&nbsp;</td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller" DisplayMode="BulletList"
                    HeaderText="We have found following Errors" ShowSummary="True" EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="15%"></td>
                        <td valign="top" align="left" width="20%">
                            <input id="lbsubmit" accesskey="s" type="submit" onclick="return validateForm()" value="Manual Open Lock"
                                name="lbsubmit" visible="false" runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lblmhsumbit" accesskey="s" type="submit" onclick="return validateForm()" value="Auto Open MH Lock"
                                name="lblmhsumbit" runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lbauto" accesskey="s" type="submit" onclick="return validateForm()" value="Auto Open S&G Lock"
                                name="lbauto" runat="server">
                        </td>
                        <td valign="top" align="left" width="15%">
                            <input id="lblperto" accesskey="s" type="submit" onclick="return validateForm()" value="Auto Open PERTO Lock"
                                name="lbauto" runat="server">
                          
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input accesskey="c" type="button" onclick="cancelme('../default.aspx')" value="Cancel">
                        </td>
                        <td width="30%"></td>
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
                <table>
                    <tr>
                        <td valign="top" align="left">
                            <span class="normalTextSmaller"><font color="red"><b>*</b></font>
                                are required fields</span>&nbsp;
											
												<asp:Label ID="lblquery" runat="server" Visible="False"></asp:Label>
                            <asp:Label ID="lblmsg" runat="server" Font-Bold="True" ForeColor="#ff0033"></asp:Label>&nbsp;
												<input id="checkprocess" runat="server" type="hidden" name="checkprocess">
                        </td>
                        <td valign="top" align="left">
                            <div id="divmh" style="width: 15px; height: 15px; background-color: Brown; layer-background-color: red">
                            </div>
                            &nbsp;
                        </td>

                        <td valign="top" align="left">
                            <span class="normalTextSmaller">MH Lock</span>
                        </td>
                        <td valign="bottom" align="left">
                            <div id="divsng" style="width: 15px; height: 15px; background-color: Blue; layer-background-color: red">
                            </div>
                            &nbsp;
                        </td>

                        <td valign="top" align="left">
                            <span class="normalTextSmaller">S & G Lock</span>
                        </td>

                        <td valign="bottom" align="left">
                            <div id="divsng" style="width: 15px; height: 15px; background-color: Green; layer-background-color: Green">
                            </div>
                            &nbsp;
                        </td>

                        <td valign="top" align="left">
                            <span class="normalTextSmaller">PERTO Lock</span>
                        </td>

                    </tr>
                </table>
            </td>

        </tr>
        <tr>
            <td>&nbsp;</td>
            <td colspan="2">
                <div id="lkstatus" runat="server">
                    <table border="0" cellpadding="1" cellspacing="1" width="100%">
                        <tr>
                            <td colspan="6" bgcolor="#117fc0">
                                <asp:Label runat="server" Text="Lock Generation Result" CssClass="normaltextsmallerbold" ForeColor="White"
                                    ID="Label1"></asp:Label>
                            </td>
                        </tr>
                        <tr bgcolor="#eeeeee">
                            <td>
                                <asp:Label runat="server" Text="Lock Name" CssClass="normaltextsmallerbold" ID="Label2"></asp:Label>
                            </td>
                            <td style="width: 209px">
                                <asp:Label runat="server" Text="Sent To Process" CssClass="normaltextsmallerbold" ID="Label3"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" Text="Get Combination" CssClass="normaltextsmallerbold" ID="Label4"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" Text="Error In Lock" CssClass="normaltextsmallerbold" ID="Label5"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" Text="Open In eCall" CssClass="normaltextsmallerbold" ID="Label8"></asp:Label>
                            </td>
                            <td>
                                <asp:Label runat="server" Text="Open In eRouting" CssClass="normaltextsmallerbold" ID="Label9"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="height: 25px">
                                <asp:Label runat="server" Text="SNG" CssClass="normaltextsmaller" ID="Label6"></asp:Label>
                            </td>
                            <td style="height: 25px; width: 209px;">
                                <asp:LinkButton ID="lbsgsend" runat="server" CssClass="normaltextsmaller" ForeColor="blue"></asp:LinkButton>
                            </td>
                            <td style="height: 25px">
                                <asp:LinkButton ID="lbsngopen" runat="server" CssClass="normaltextsmaller" ForeColor="blue"></asp:LinkButton>
                            </td>
                            <td style="height: 25px">
                                <asp:LinkButton ID="lbsngerror" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                            <td style="height: 25px">
                                <asp:LinkButton ID="lbsngecall" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                            <td style="height: 25px">
                                <asp:LinkButton ID="lbsngerouting" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr bgcolor="#eeeeee">
                            <td>
                                <asp:Label runat="server" Text="MH" CssClass="normaltextsmaller" ID="Label7"></asp:Label>
                            </td>
                            <td style="width: 209px">
                                <asp:LinkButton ID="lbcenconsend" runat="server" CssClass="normaltextsmaller"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lbcenconopen" runat="server" CssClass="normaltextsmaller"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lbcenconerror" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lbcenconecall" runat="server" CssClass="normaltextsmaller"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:Label runat="server" CssClass="normaltextsmaller" ID="lblcenconerout" Text="0"></asp:Label>
                            </td>
                        </tr>
                        <tr bgcolor="#eeeeee">
                            <td>
                                <asp:Label runat="server" Text="PERTO" CssClass="normaltextsmaller" ID="Label10"></asp:Label>
                            </td>
                            <td style="width: 209px">
                                <asp:LinkButton ID="lblpertosend" runat="server" CssClass="normaltextsmaller" ForeColor="Green"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lblpertoopen" runat="server" CssClass="normaltextsmaller" ForeColor="Green"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lblpertoerror" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lblpertoecall" runat="server" CssClass="normaltextsmaller"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lblpertorouting" runat="server" CssClass="normaltextsmaller" ForeColor="red"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>		
					
		 <cc1:ModalPopupExtender ID="mp1" runat="server" PopupControlID="Pertopnl" TargetControlID="LinkButtonErrorLockToBeOpenPerto"
        CancelControlID="Button1">
    </cc1:ModalPopupExtender>
    <asp:Panel ID="Pertopnl" runat="server" CssClass="Popup">
        <%--style = "display:none;overflow:scroll;">--%>
        <table>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lblSearchatm" runat="server" Text="Atm Number"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txtatmsearch" runat="server" Width="200px"></asp:TextBox>&nbsp;&nbsp;
                </td>
                <td>
                    <asp:Label ID="lblsearchError" runat="server" Text="Error Msg"></asp:Label>
                </td>
                <td>
                    <asp:TextBox ID="txterrorsearch" runat="server" Width="200px"></asp:TextBox><br />
                </td>
                <td>
                     <asp:Button ID="Button3" runat="server" Text="Search" />
                </td>
            </tr>


        </table>





        <div style="margin: 10px 10px 10px 10px; overflow: scroll;">
            <asp:DataGrid ID="GridviewPerto" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                EnableViewState="True" DataKeyField="atmid" ShowFooter="true" AutoGenerateColumns="False"
                BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="1 px"
                AllowSorting="True" BorderColor="#ffffff" AllowPaging="True">
                <HeaderStyle Font-Bold="True" CssClass="grid-header" ></HeaderStyle>
                <PagerStyle CssClass="smlheading"></PagerStyle>
                <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                <Columns>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblcheck" runat="server" Text='Select'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:CheckBox ID="chkcheck" runat="server" />
                        </ItemTemplate>
                    </asp:TemplateColumn>
                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblatmnumber" runat="server" Text='Atmnumber'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataatmnumber" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Atmnumber")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <%--<asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblRequestId" runat="server" Text='RequestId'   Visible="false" ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldataRequestId" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.RequestId")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="250px" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="250px" VerticalAlign="Top"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblErrorMessage" runat="server" Text='Error Message'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataErrorMessage" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.ErrorMessage")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <asp:TemplateColumn Visible="false">
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblDailyRunatmid" runat="server" Text='DailyRunatmid'   Visible="false"  ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldataDailyRunatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.DailyRunatmid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>

                    <%--<asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblatmid" runat="server" Text='atmid'   Visible="false" ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldataatmid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>

                    <%--  <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lbldailyrunid" runat="server" Text='dailyrunid'   Visible="false" ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldatadailyrunid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.dailyrunid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>

                    <%-- <asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblemployeeid" runat="server" Text='employeeid'   Visible="false"  ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldataemployeeid" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeeid")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblOtc_Hour" runat="server" Text='OTC Hour'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:DropDownList ID="lbldataOtc_Hour" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Otc_Hour")%>' Visible="True" Width="50px">
                                <asp:ListItem Value="4">4</asp:ListItem>
                                <asp:ListItem Value="8">8</asp:ListItem>
                                <asp:ListItem Value="12">12</asp:ListItem>
                                <asp:ListItem Value="24" Selected="True">24</asp:ListItem>
                            </asp:DropDownList>

                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblRequestDate" runat="server" Text='Request Date'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataRequestDate" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.RequestDate")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblLockSerial" runat="server" Text='LockSerial'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataLockSerial" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.LockSerial")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="100px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="100px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblTouchKeySerial" runat="server" Text='TouchKeySerial'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataTouchKeySerial" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.TouchKeySerial")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblPin" runat="server" Text='Pin'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldataPin" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.Pin")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                      <asp:TemplateColumn>
                        <HeaderStyle HorizontalAlign="left" Width="50px" CssClass="grid-header" VerticalAlign="Middle"></HeaderStyle>
                        <ItemStyle HorizontalAlign="left" Width="50px" VerticalAlign="Top" CssClass="grid-first-item"></ItemStyle>
                        <HeaderTemplate>
                            <asp:Label ID="lblEmpId" runat="server" Text='Pin'></asp:Label>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbldatalblEmpId" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.employeeid")%>'
                                Visible="True" />
                        </ItemTemplate>
                    </asp:TemplateColumn>

                    <%--<asp:TemplateColumn>
                                <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                                </HeaderStyle>
                                <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                                </ItemStyle>
                                <HeaderTemplate>
                                    <asp:Label ID="lblOperationCode" runat="server" Text='OperationCode'   Visible="false"  ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lbldataOperationCode" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.OperationCode")%>'
                                        Visible="false" />
                                </ItemTemplate>
                            </asp:TemplateColumn>--%>
                </Columns>
            </asp:DataGrid>

        </div>
        <center> 
            
            
            
            <asp:Button ID="Button2" runat="server" Text="Submit" />
            <asp:Button ID="Button1" runat="server" Text="Close" />
        </center>
    </asp:Panel>			
		</asp:Content> 