<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"
    CodeFile="frmaddannexure.aspx.vb" Inherits="BASS.frmaddannexure" %>

<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;<a href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;E-CDP</font>
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0" /><font face="arial"
        size="1">&nbsp;Stop Feasibility &nbsp;</font>

    <script language="javascript" type="text/javascript">
        function chkFeasible(obj) {
            ValidatorEnable(document.getElementById('<%=rfvagencylimit.ClientID%>'), obj);
            ValidatorEnable(document.getElementById('<%=rfvcharges.ClientID%>'), obj);
           
            //if (obj == true) {                
                //document.getElementById('ctl00_CPH2_lblcstar').style.display;
                //document.getElementById('ctl00_CPH2_lblalstar').style.display;

            //} else {
                
                //document.getElementById('ctl00_CPH2_lblcstar').style.display = 'none';
                //document.getElementById('ctl00_CPH2_lblalstar').style.display = 'none';
            //}
        }

        function chkBCL(obj) {
            ValidatorEnable(document.getElementById('<%=rfvkm.ClientID%>'), obj);
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="1" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
        </tr>
        
        <tr>
            <td colspan="2" style="background: gray; color : White;font-weight:bold  ">
                <asp:Label ID="lblheader1" Text="Customer Feasibility Information" Font-Size ="Small"  Font-Bold="true"
                    runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="100%">
                <table border="0" width="100%">
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Client Name</span>
                        </td>
                        <td width="80%">
                            <asp:Label runat="server" CssClass="normalTextSmaller" ID="lblclientname"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Stop Address</span>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <asp:Label runat="server" ID="lbladdress" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Cash Pickup Limit</span>
                        </td>
                        <td width="80%">
                            <asp:Label runat="server" ID="lbllimit" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">On / Beat Call</span>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <asp:Label runat="server" ID="lblonbeatcall" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Request Date</span>
                        </td>
                        <td width="80%">
                            <asp:Label runat="server" ID="lblrequestdate" CssClass="normalTextSmaller"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2" style="background: gray; color : White;font-weight:bold  ">
                            <asp:Label ID="lblheader2" Text="Brinks Feasibility Information" Font-Size="Small" Font-Bold="true"
                                runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Service Type</span>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <table width="100%" border="0">
                                <tr>
                                    <td width="5%">
                                        <asp:RadioButton ID="rdopickup" CssClass="normalTextSmaller" GroupName="servicetype"
                                            runat="server" Text="Pickup" Checked="true" />
                                    </td>
                                    <td width="95%">
                                        <asp:RadioButton ID="rdodelivery" CssClass="normalTextSmaller" GroupName="servicetype"
                                            runat="server" Text="Delivery" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Feasible</span>
                        </td>
                        <td width="80%">
                            <table width="100%" border="0">
                                <tr>
                                    <td width="5%">
                                        <asp:RadioButton ID="rdofeasibleYes" OnClick="return chkFeasible(true);" CssClass="normalTextSmaller"
                                            GroupName="feasible" runat="server" Text="Yes" Checked="true" />
                                    </td>
                                    <td width="95%">
                                        <asp:RadioButton ID="rdofeasibleNo" OnClick="return chkFeasible(false);" CssClass="normalTextSmaller"
                                            GroupName="feasible" runat="server" Text="No" Checked="false" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Beyond City Limit</span>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <table width="100%" border="0">
                                <tr>
                                    <td width="5%">
                                        <asp:RadioButton ID="rdobclYes" OnClick="return chkBCL(true);" CssClass="normalTextSmaller"
                                            GroupName="bcl" runat="server" Text="Yes" Checked="true" />
                                    </td>
                                    <td width="95%">
                                        <asp:RadioButton ID="rdobclNo" OnClick="return chkBCL(false);" CssClass="normalTextSmaller"
                                            GroupName="bcl" runat="server" Text="No" Checked="false" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">KM</span>
                            <asp:Label ID="lblkmstar" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </td>
                        <td width="80%">
                            <asp:TextBox ID="txtkm" MaxLength="11" runat="server" CssClass="fr2"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvkm" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtkm" ErrorMessage=" Please Enter KM." Display="None"> </asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvkm" runat="server" ErrorMessage="Please enter numbers only"
                                CssClass="normalTextSmaller" ControlToValidate="txtkm" Type="Integer"
                                Operator="DataTypeCheck" Display="Dynamic"></asp:CompareValidator>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Sol ID</span>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtsolid" MaxLength="25" runat="server" CssClass="fr2"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Agency Limit</span>
                            <asp:Label ID="lblalstar" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </td>
                        <td width="80%">
                            <asp:TextBox ID="txtagencylimit" MaxLength="11" runat="server" CssClass="fr2"></asp:TextBox>
                            <asp:CompareValidator ID="cvagencylimit" runat="server" ErrorMessage="Please enter numbers only"
                                CssClass="normalTextSmaller" ControlToValidate="txtagencylimit" Type="Currency"
                                Operator="DataTypeCheck" Display="Dynamic"></asp:CompareValidator>
                            <asp:RequiredFieldValidator ID="rfvagencylimit" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtagencylimit" ErrorMessage=" Please Enter Agency Limit."
                                Display="None"> </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td width="20%">
                            <span class="normalTextSmallerBold">Charges</span>
                            <asp:Label ID="lblcstar" runat="server" Text="" ForeColor="Red" Font-Bold="true"></asp:Label>
                        </td>
                        <td width="80%" bgcolor="#eeeeee">
                            <asp:TextBox ID="txtcharges" MaxLength="11" runat="server" CssClass="fr2"></asp:TextBox>
                            <asp:CompareValidator ID="cvcharges" runat="server" ErrorMessage="Please enter numbers only"
                                CssClass="normalTextSmaller" ControlToValidate="txtcharges" Type="Currency" Operator="DataTypeCheck"
                                Display="Dynamic"></asp:CompareValidator>
                            <asp:RequiredFieldValidator ID="rfvcharges" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtcharges" ErrorMessage=" Please Enter Charges." Display="None"> </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                        </td>
                    </tr>
                    <tr>
                        <td width="20">
                        </td>
                        <td width="80">
                            <table width="100%" border="0">
                                <tr>
                                    <td width="10%">
                                        <input id="btnsubmit" runat="server" accesskey="S" type="button" value="Submit" />
                                    </td>
                                    <td width="90%">
                                        <input id="btncancel" runat="server" accesskey="C" type="button" value="Cancel" style="width: 62px" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:ValidationSummary ID="vs" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td class="normalTextSmaller" align="center" colspan="2">
                            <asp:Label ID="lblmessage" runat="server" ForeColor="Red" Font-Size="8" Font-Bold="true"
                                EnableViewState="False"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <!--#Include virtual="../includes/hotkeyedit.inc"-->
            </td>
        </tr>
    </table>
</asp:Content>
