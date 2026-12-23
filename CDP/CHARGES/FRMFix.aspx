<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="FRMFix.aspx.vb" Inherits="BASS.FRMFix" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Rule&nbsp;

        <script language="javascript" type="text/javascript">
            function handleChange(cb, txtfromamount, txttoamount, txtcharges) {

                var TextBox1 = document.getElementById(txtfromamount);
                var TextBox2 = document.getElementById(txttoamount);
                var TextBox3 = document.getElementById(txtcharges);

                if (cb.checked == true) {


                    TextBox1.disabled = false;
                    if (TextBox2 != null) {
                        TextBox2.disabled = false;
                    }
                    if (TextBox3 != null) {
                        TextBox3.disabled = false;
                    }

                } else {
                    TextBox1.disabled = true;
                    if (TextBox2 != null) {
                        TextBox2.disabled = true;
                    }
                    if (TextBox3 != null) {
                        TextBox3.disabled = true;
                    }
                };



            }

            function handleBCLClick(cb, txtKM, ddlChargeType, txtBClCharges, txtPKMCharges, rdaSingle, rdaRound) {
                var TextBox1 = document.getElementById(txtKM);
                var DropDown1 = document.getElementById(ddlChargeType);
                var TextBox2 = document.getElementById(txtBClCharges);
                var TextBox3 = document.getElementById(txtPKMCharges);

                var Rd1 = document.getElementById(rdaSingle);

                var Rd2 = document.getElementById(rdaRound);

                //alert(DropDown1)
                if (cb.checked == true) {

                    if (TextBox1 != null)
                    { TextBox1.disabled = false; }
                    if (DropDown1 != null)
                    { DropDown1.disabled = false; }

                    if (TextBox2 != null) {
                        TextBox2.disabled = false;
                    }
                    if (TextBox3 != null) {
                        TextBox3.disabled = false;
                    }
                    if (Rd1 != null) {

                        Rd1.disabled = false;
                    }
                    if (Rd2 != null) {
                        Rd2.checked = true;
                        Rd2.disabled = false;
                    }

                } else {
                    if (TextBox1 != null)
                    { TextBox1.disabled = true; }
                    if (DropDown1 != null)
                    { DropDown1.disabled = true; }
                    if (TextBox2 != null) {
                        TextBox2.disabled = true;
                    }
                    if (TextBox3 != null) {
                        TextBox3.disabled = true;
                    }
                    if (rdaSingle != null) {
                        rdaSingle.disabled = true;
                    }
                    if (rdaRound != null) {
                        rdaRound.disabled = true;
                    }
                };
            }

            function handleSelectionChanged(ddlChargeType, lblCharges) {
                //alert(ddlChargeType.option[ddlChargeType.selectedindex].value)
                var lable1 = document.getElementById(lblCharges);
                //alert(lable1)
                if (ddlChargeType.option[ddlChargeType.selectedindex].value == 2) {
                    if (lable1 != null) {
                        lable1.style.display = '';
                    }
                    else {
                        lable1.style.display = 'none';
                    };
                }
            }

            function CheckPercentages() {
                if (document.getElementById('ctl00_CPH2_chkBclCharges').checked == true) {
                    var e = document.getElementById('ctl00_CPH2_ddlBCLChargeType');
                    if (e.options[e.selectedIndex].text == 'BCL Percentages') {
                        if (parseInt(document.getElementById('ctl00_CPH2_txtBClCharges').value) > 100) {
                            alert('Length of BCL Percentages charges should be less than ')
                            return false;
                        }
                    }

                }


                if (document.getElementById(cb).checked == true) {
                    if ((document.getElementById(txtcharges).value.length > 3) && (e.options[e.selectedIndex].text == chargetype)) {
                        return false;
                    } else {
                        return true;
                    }
                }

            }
            
        </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td valign="top" width="15%">
                            <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="55%">
                            <asp:DropDownList ID="ddlbilltocust" runat="server" Width="50%" AutoPostBack="true"
                                DataTextField="billtocustomer" DataValueField="billtocustomerid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="Rangevalidator2" runat="server" ControlToValidate="ddlbilltocust"
                                MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Billing Customer."
                                CssClass="normalTextSmallerBold"></asp:RangeValidator>
                        </td>
                        <td width="30%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="15%">
                            <span class="normalTextSmallerBold">Service Customer<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="55%" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlcustname" runat="server" Width="50%" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="Rangevalidator1" runat="server" ControlToValidate="ddlcustname"
                                MinimumValue="1" MaximumValue="9999999" ErrorMessage="Please Select Service Customer."
                                CssClass="normalTextSmallerBold"></asp:RangeValidator>
                        </td>
                        <td width="50%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="15%">
                            <span class="normalTextSmallerBold">Branch<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="55%">
                            <asp:DropDownList ID="ddlbranch" runat="server" Width="50%" AutoPostBack="true" DataTextField="branchname"
                                DataValueField="branchid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="rvbranch" runat="server" ControlToValidate="ddlbranch" MinimumValue="1"
                                MaximumValue="9999999" ErrorMessage="Please Select branch." CssClass="normalTextSmallerBold"></asp:RangeValidator>
                        </td>
                        <td width="50%">
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="15%">
                            <span class="normalTextSmallerBold">Stop<font color="red"> <b>*</b></font></span>
                        </td>
                        <td valign="top" align="left" width="55%" bgcolor="#eeeeee">
                            <asp:DropDownList ID="ddlstop" runat="server" Width="50%" DataTextField="stopname"
                                DataValueField="stopid">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="rvstop" runat="server" ControlToValidate="ddlstop" MinimumValue="1"
                                MaximumValue="9999999" ErrorMessage="Please Select Stop." CssClass="normalTextSmallerBold"></asp:RangeValidator>
                        </td>
                        <td width="50%">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                          <td colspan="4" style="background:gray; color:White;" >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White" >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        Charges
                                    </td>
                                    <td width="40%" valign="middle" >
                                        <asp:CheckBox ID="chkChargesApp" CssClass="normalTextSmallerBold" Text="Apply to all above selected criteria" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td class="smlGroupHeading" valign="top" width="100%" colspan="6">
                                        Fix
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <span class="normalTextSmallerBold">From Pickup Amount<font color="red"> <b>*</b></font></span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtFrmAmt" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="normalTextSmaller"
                                            ControlToValidate="txtFrmAmt" ErrorMessage=" Enter From Amount" Display="Dynamic"> </asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="cvAge" runat="server" ErrorMessage="Please enter numbers only"
                                            CssClass="normalTextSmaller" ControlToValidate="txtFrmAmt" Type="Currency" Operator="DataTypeCheck"
                                            Display="Dynamic"></asp:CompareValidator>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Pickup Amount<font color="red"> <b>*</b></font></span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtToAmt" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="normalTextSmaller"
                                            ControlToValidate="txtToAmt" ErrorMessage=" Enter To Amount" Display="Dynamic"> </asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator1" runat="server" ErrorMessage="Please enter numbers only"
                                            CssClass="normalTextSmaller" ControlToValidate="txtFrmAmt" Type="Currency" Operator="DataTypeCheck"
                                            Display="Dynamic"></asp:CompareValidator>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges<font color="red"> <b>*</b></font></span>
                                    </td>
                                    <td valign="top" align="left" width="14%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtCharges" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" CssClass="normalTextSmaller"
                                            ControlToValidate="txtCharges" ErrorMessage=" Enter Charges" Display="Dynamic"> </asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="CompareValidator3" runat="server" ErrorMessage="Please enter numbers only"
                                            CssClass="normalTextSmaller" ControlToValidate="txtCharges" Type="Currency" Operator="DataTypeCheck"
                                            Display="Dynamic"></asp:CompareValidator>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td class="smlGroupHeading" valign="top" width="100%" colspan="6">
                                        Enhancement
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <asp:CheckBox ID="chkVar1" runat="server" CssClass="normalTextSmallerBold" onclick="handleChange(this,'ctl00_CPH2_txtVarfrm1','ctl00_CPH2_txtVarTo1','ctl00_CPH2_txtVarCh1');" />
                                        <span class="normalTextSmallerBold">From Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarfrm1" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarTo1" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td valign="top" align="left" width="14%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarCh1" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <asp:CheckBox ID="chkVar2" runat="server" CssClass="normalTextSmallerBold" onclick="handleChange(this,'ctl00_CPH2_txtVarfrm2','ctl00_CPH2_txtVarTo2','ctl00_CPH2_txtVarCh2');" />
                                        <span class="normalTextSmallerBold">From Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%">
                                        <asp:TextBox ID="txtVarfrm2" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%">
                                        <asp:TextBox ID="txtVarTo2" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td valign="top" align="left" width="14%">
                                        <asp:TextBox ID="txtVarCh2" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <asp:CheckBox ID="chkVar3" runat="server" CssClass="normalTextSmallerBold" onclick="handleChange(this,'ctl00_CPH2_txtVarfrm3','ctl00_CPH2_txtVarTo3','ctl00_CPH2_txtVarCh3');" />
                                        <span class="normalTextSmallerBold">From Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarfrm3" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarTo3" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td valign="top" align="left" width="14%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarCh3" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <asp:CheckBox ID="chkVar4" runat="server" CssClass="normalTextSmallerBold" onclick="handleChange(this,'ctl00_CPH2_txtVarfrm4','ctl00_CPH2_txtVarTo4','ctl00_CPH2_txtVarCh4');" />
                                        <span class="normalTextSmallerBold">From Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%">
                                        <asp:TextBox ID="txtVarfrm4" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%">
                                        <asp:TextBox ID="txtVarTo4" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td valign="top" align="left" width="14%">
                                        <asp:TextBox ID="txtVarCh4" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                                <tr>
                                    <td valign="top" width="18%">
                                        <asp:CheckBox ID="chkVar5" runat="server" CssClass="normalTextSmallerBold" onclick="handleChange(this,'ctl00_CPH2_txtVarfrm5','ctl00_CPH2_txtVarTo5','ctl00_CPH2_txtVarCh5');" />
                                        <span class="normalTextSmallerBold">From Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarfrm5" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="16%">
                                        <span class="normalTextSmallerBold">To Excess Amount</span>
                                    </td>
                                    <td valign="top" align="left" width="16%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarTo5" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td valign="top" width="8%">
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td valign="top" align="left" width="14%" bgcolor="#eeeeee">
                                        <asp:TextBox ID="txtVarCh5" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="12%">
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr >
                        <td colspan="4" style="background:gray; color:White;"  >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White "  >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        Merging Charges
                                    </td>
                                    <td width="40%" valign="middle" align="left"  >
                                        <asp:CheckBox ID="chkMergApp" CssClass="normalTextSmallerBold"  Text="Apply to all above selected criteria"  runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td width="15%">
                                        <asp:CheckBox ID="chkmergingcharges" runat="server" onclick="handleChange(this,'ctl00_CPH2_txtmergingcharges','','');" />
                                        <span class="normalTextSmallerBold">Per Bundle Charges</span>
                                    </td>
                                    <td width="85%">
                                        <asp:TextBox ID="txtmergingcharges" runat="server" CssClass="fr2" Enabled="false"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                          <td colspan="4" style="background:gray; color:White;" >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White" >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        Counting Charges
                                    </td>
                                    <td width="40%" valign="middle">
                                        <asp:CheckBox ID="chkCountingApp" CssClass="normalTextSmallerBold" Text="Apply to all above selected criteria" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td width="15%">
                                        <asp:CheckBox ID="chkcountingcharges" onclick="handleChange(this,'ctl00_CPH2_txtcountingcharges','','');"
                                            runat="server" />
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td width="85%">
                                        <asp:TextBox ID="txtcountingcharges" runat="server" CssClass="fr2" Enabled="false"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                          <td colspan="4" style="background:gray; color:White;" >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White" >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        BCL Charges
                                    </td>
                                    <td width="40%" valign="middle">
                                        <asp:CheckBox ID="chkBCLApp" CssClass="normalTextSmallerBold" Text="Apply to all above selected criteria" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td width="8%">
                                        <asp:CheckBox ID="chkBclCharges" runat="server" onclick="handleBCLClick(this,'ctl00_CPH2_txtKM','ctl00_CPH2_ddlBCLChargeType','ctl00_CPH2_txtBClCharges','ctl00_CPH2_txtPKMCharges','','');" />
                                        <span class="normalTextSmallerBold">KM ></span>
                                    </td>
                                    <td width="12%">
                                        <asp:TextBox ID="txtKM" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="9%">
                                        <span class="normalTextSmallerBold">BCL Charges</span>
                                    </td>
                                    <td width="15%">
                                        <asp:TextBox ID="txtBClCharges" runat="server" CssClass="fr2" Enabled="false" MaxLength="10"
                                            Width="75px"> </asp:TextBox>
                                        <asp:Label ID="lblBCLCharges" class="normalTextSmallerBold" runat="server" Text="% on Total Pickup Charges"
                                            Visible="false"></asp:Label>
                                    </td>
                                    <td width="9%">
                                        <span class="normalTextSmallerBold">Charge Type</span>
                                    </td>
                                    <td width="47%">
                                        <asp:DropDownList ID="ddlBCLChargeType" Enabled="false" runat="server">
                                            <asp:ListItem Text="Fixed" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Percentages" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                         <td colspan="4" style="background:gray; color:White;" >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White" >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        KM Charges
                                    </td>
                                    <td width="40%" valign="middle">
                                        <asp:CheckBox ID="chkKMApp" CssClass="normalTextSmallerBold" Text="Apply to all above selected criteria" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td width="14%">
                                        <asp:CheckBox ID="chkKmCharges" onclick="handleBCLClick(this,'','','ctl00_CPH2_txtKmCharges','','ctl00_CPH2_rdSingle','ctl00_CPH2_rdRound');"
                                            runat="server" />
                                        <span class="normalTextSmallerBold">Rate Per KM Charge</span>
                                    </td>
                                    <td width="12%">
                                        <asp:TextBox ID="txtKmCharges" runat="server" CssClass="fr2" Enabled="false" Width="75px"
                                            MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="72%" class="normalTextSmallerBold">
                                        <asp:RadioButton GroupName="Trip" ID="rdSingle" runat="server" Text="Single Trip" />
                                        <asp:RadioButton GroupName="Trip" ID="rdRound" runat="server" Text="Round Trip" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                         <td colspan="4" style="background:gray; color:White;" >
                            <table cellpadding="0" cellspacing="0" width="100%" style="color:White" >
                                <tr >
                                    <td width="60%" class="normalTextSmallerBold" >
                                        Special Charges (Sunday & Holiday)
                                    </td>
                                    <td width="40%" valign="middle">
                                        <asp:CheckBox ID="chkSpecialApp" CssClass="normalTextSmallerBold" Text="Apply to all above selected criteria" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <table width="100%">
                                <tr>
                                    <td width="10%">
                                        <asp:CheckBox ID="chkSpecialCharges" onclick="handleBCLClick(this,'','ctl00_CPH2_ddlSPCharge','ctl00_CPH2_txtSpecialCharges','','','');"
                                            runat="server" />
                                        <span class="normalTextSmallerBold">Charges</span>
                                    </td>
                                    <td width="20%" valign="middle">
                                        <asp:TextBox ID="txtSpecialCharges" runat="server" CssClass="fr2" Enabled="false"
                                            MaxLength="10"> </asp:TextBox>
                                        <asp:Label ID="lblSPcharges" runat="server" class="normalTextSmallerBold" Text="% on Total Charges"
                                            Visible="false"></asp:Label>
                                    </td>
                                    <td width="10%">
                                        <span class="normalTextSmallerBold">Charge Type</span>
                                    </td>
                                    <td width="64%" valign="middle">
                                        <asp:DropDownList ID="ddlSPCharge" runat="server" Enabled="False">
                                            <%-- onchange="handleSelectionChanged(this,'ctl00_CPH2_lblSPcharges')"--%>
                                            <asp:ListItem Text="Fixed" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Percentages" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td>
                &nbsp;
            </td>
        </tr>
        <tr align="left">
            <td align="left" valign="middle" width="100%">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit"></asp:Button>&nbsp;&nbsp;
                <input id="btnclose" accesskey="C" type="button" value="Cancel" runat="server">
            </td>
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="4">
                <asp:Label ID="lblmessage" runat="server" ForeColor="Red" Font-Size="8" Font-Bold="true"
                    EnableViewState="False"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table width="100%">
                    <tr>
                        <td colspan="2">
                            <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                                DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                                ShowSummary="True"></asp:ValidationSummary>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</asp:Content>
