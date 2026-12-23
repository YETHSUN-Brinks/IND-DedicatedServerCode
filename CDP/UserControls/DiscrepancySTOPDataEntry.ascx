<%@ Control Language="VB" AutoEventWireup="false" CodeFile="DiscrepancySTOPDataEntry.ascx.vb"
    Inherits="UserControls_DiscrepancySTOPDataEntry" %>
<asp:ScriptManager ID="ScriptManager1" runat="server">
</asp:ScriptManager>

<script language="javascript" type="text/javascript">

    function updateamt() {

        var dsn2000m = document.getElementById('<%=Text2000M.ClientID %>');   // added on 10/01/2017
        var dsn1000m = document.getElementById('<%=Text1000M.ClientID %>');
        var dsn500m = document.getElementById('<%=Text500M.ClientID %>');
        var dsn200m = document.getElementById('<%=Text200M.ClientID %>');
        var dsn100m = document.getElementById('<%=Text100M.ClientID %>');
        var dsn50m = document.getElementById('<%=Text50M.ClientID %>');
        var dsn20m = document.getElementById('<%=Text20M.ClientID %>');
        var dsn10m = document.getElementById('<%=Text10M.ClientID %>');
        var dsn5m = document.getElementById('<%=Text5M.ClientID %>');


        var TextBoxMAmt = document.getElementById('<%=TextBoxMAmt.ClientID %>');
        var TextBoxMNotes = document.getElementById('<%=TextBoxMNotes.ClientID %>');


        TextBoxMAmt.value = dsn2000m.value * 2000 + dsn1000m.value * 1000 + dsn500m.value * 500 + dsn200m.value * 200 + dsn100m.value * 100 + dsn50m.value * 50 + dsn20m.value * 20 + dsn10m.value * 10 + dsn5m.value * 5
        TextBoxMNotes.value = dsn2000m.value * 1 + dsn1000m.value * 1 + dsn500m.value * 1 + dsn200m.value * 1 + dsn100m.value * 1 + dsn50m.value * 1 + dsn20m.value * 1 + dsn10m.value * 1 + dsn5m.value * 1

        var dsn2000c = document.getElementById('<%=Text2000C.ClientID %>');   // added on 10/01/2017
        var dsn1000c = document.getElementById('<%=Text1000C.ClientID %>');
        var dsn500c = document.getElementById('<%=Text500C.ClientID %>');
        var dsn200c = document.getElementById('<%=Text200C.ClientID %>');
        var dsn100c = document.getElementById('<%=Text100C.ClientID %>');
        var dsn50c = document.getElementById('<%=Text50C.ClientID %>');
        var dsn20c = document.getElementById('<%=Text20C.ClientID %>');
        var dsn10c = document.getElementById('<%=Text10C.ClientID %>');
        var dsn5c = document.getElementById('<%=Text5C.ClientID %>');


        var TextBoxAmtF = document.getElementById('<%=TextBoxAmtF.ClientID %>');
        var TextBoxNotesF = document.getElementById('<%=TextBoxNotesF.ClientID %>');


        TextBoxAmtF.value = dsn2000c.value * 2000 + dsn1000c.value * 1000 + dsn500c.value * 500 + dsn200c.value * 200 + dsn100c.value * 100 + dsn50c.value * 50 + dsn20c.value * 20 + dsn10c.value * 10 + dsn5c.value * 5
        TextBoxNotesF.value = dsn2000c.value * 1 + dsn1000c.value * 1 + dsn500c.value * 1 + dsn200c.value * 1 + dsn100c.value * 1 + dsn50c.value * 1 + dsn20c.value * 1 + dsn10c.value * 1 + dsn5c.value * 1


        var dsn2000s = document.getElementById('<%=Text2000s.ClientID %>');   // added on 10/01/2017
        var dsn1000s = document.getElementById('<%=Text1000s.ClientID %>');
        var dsn500s = document.getElementById('<%=Text500s.ClientID %>');
        var dsn200s = document.getElementById('<%=Text200s.ClientID %>');
        var dsn100s = document.getElementById('<%=Text100s.ClientID %>');
        var dsn50s = document.getElementById('<%=Text50s.ClientID %>');
        var dsn20s = document.getElementById('<%=Text20s.ClientID %>');
        var dsn10s = document.getElementById('<%=Text10s.ClientID %>');
        var dsn5s = document.getElementById('<%=Text5s.ClientID %>');


        var TextBoxAmts = document.getElementById('<%=TextBoxAmts.ClientID %>');
        var TextBoxNotes = document.getElementById('<%=TextBoxNotes.ClientID %>');


        TextBoxAmts.value = dsn2000s.value * 2000 + dsn1000s.value * 1000 + dsn500s.value * 500 + dsn200s.value * 200 + dsn100s.value * 100 + dsn50s.value * 50 + dsn20s.value * 20 + dsn10s.value * 10 + dsn5s.value * 5
        TextBoxNotes.value = dsn2000s.value * 1 + dsn1000s.value * 1 + dsn500s.value * 1 + dsn200s.value * 1 + dsn100s.value * 1 + dsn50s.value * 1 + dsn20s.value * 1 + dsn10s.value * 1 + dsn5s.value * 1


        var dsn2000e = document.getElementById('<%=Text2000e.ClientID %>');      // added on 10/01/2017
        var dsn1000e = document.getElementById('<%=Text1000e.ClientID %>');
        var dsn500e = document.getElementById('<%=Text500e.ClientID %>');
        var dsn200e = document.getElementById('<%=Text200e.ClientID %>');
        var dsn100e = document.getElementById('<%=Text100e.ClientID %>');
        var dsn50e = document.getElementById('<%=Text50e.ClientID %>');
        var dsn20e = document.getElementById('<%=Text20e.ClientID %>');
        var dsn10e = document.getElementById('<%=Text10e.ClientID %>');
        var dsn5e = document.getElementById('<%=Text5e.ClientID %>');


        var TextBoxAmtExcess = document.getElementById('<%=TextBoxNotee.ClientID %>');
        var TextBoxNotee = document.getElementById('<%=TextBoxAmtExcess.ClientID %>');


        TextBoxNotee.value = dsn2000e.value * 2000 + dsn1000e.value * 1000 + dsn500e.value * 500 + dsn200e.value * 200 + dsn100e.value * 100 + dsn50e.value * 50 + dsn20e.value * 20 + dsn10e.value * 10 + dsn5e.value * 5
        TextBoxAmtExcess.value = dsn2000e.value * 1 + dsn1000e.value * 1 + dsn500e.value * 1 + dsn200e.value * 1 + dsn100e.value * 1 + dsn50e.value * 1 + dsn20e.value * 1 + dsn10e.value * 1 + dsn5e.value * 1


        var txtdsnote = document.getElementById('<%=txtdsnote.ClientID %>');
        var txtdsnoteamt = document.getElementById('<%=txtdsnoteamt.ClientID %>');

        txtdsnote.value = TextBoxMNotes.value * 1 + TextBoxNotesF.value * 1 + TextBoxNotes.value * 1 + TextBoxAmtExcess.value * 1
        txtdsnoteamt.value = parseInt(TextBoxMAmt.value) + parseInt(TextBoxAmtF.value) + parseInt(TextBoxAmts.value) + parseInt(TextBoxNotee.value)        
    }
       
</script>

<style type="text/css">
    .top
    {
        border-top: thin solid;
        border-color: black;
    }
    
    .bottom
    {
        border-bottom: thin solid;
        border-color: black;
    }
    
    .left
    {
        border-left: thin solid;
        border-color: black;
    }
    
    .right
    {
        border-right: thin solid;
        border-color: black;
    }
    .style1
    {
        width: 80px;
    }
    .style2
    {
        width: 78px;
    }
    .style3
    {
        width: 82px;
    }
    .style4
    {
        width: 84px;
    }
    .style5
    {
        width: 93px;
    }
    .style6
    {
        width: 112px;
    }
    .style7
    {
        width: 206px;
    }
</style>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <table class="tan-border" width="100%" cellpadding="0" cellspacing="0" align="left">
            <tr>
                <td height="18" align="left" valign="top" class="grid-header" bgcolor="#117fc0">
                    <label>
                    </label>
                    <span id="msg"></span>
                    <asp:Label ID="lbltitle" ForeColor="white" Text="CDP Discrepancy Entry" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <table border="0" width="100%">
                        <tr>
                            <td align="left">
                                <b><span class="normalTextSmallerBold">Branch Name:</span></b>
                                <asp:Label ID="LblBranch" runat="server" Text="#"></asp:Label>
                            </td>
                            <td>
                            </td>
                            <td>
                                <b><span class="normalTextSmallerBold">Billing Cust:</span></b>
                                <asp:Label ID="LblBillingCust" runat="server" Text="#"></asp:Label>
                            </td>
                            <td align="left">
                                &nbsp;
                            </td>
                </td>
                <td>
                    <b><span class="normalTextSmallerBold">Service Cust:</span></b>
                    <asp:Label ID="LblServiseCust" runat="server" Text="#"></asp:Label>
            </tr>
            <tr>
                </td>
                <td align="left">
                    <b><span class="normalTextSmallerBold">STOP ID:</span></b>
                    <asp:Label ID="Lblstopid" runat="server" Text="#"></asp:Label>
                </td>
                <td>
                </td>
                <td>
                    <b><span class="normalTextSmallerBold">PickUp Date:</span></b>
                    <asp:Label ID="Lblpickupdate" runat="server" Text="#"></asp:Label>
                </td>
                <td align="right">
                    &nbsp;
                </td>
                <td>
                    <b><span class="normalTextSmallerBold">Deposit Slip No.:</span></b><asp:Label ID="LblDepNo"
                        runat="server" Text="#"></asp:Label>
                </td>
                <td align="right">
                    &nbsp;
                </td>
            </tr>
            <tr>
                </td>
                <td align="left">
                    <b><span class="normalTextSmallerBold">Seal No.:</span></b>
                    <asp:Label ID="LblSealNo" runat="server" Text="#"></asp:Label>
                </td>
                <td>
                </td>
                <td>
                    <b><span class="normalTextSmallerBold">Actual Amt:</span></b>
                    <%-- <asp:Label ID="LblScratchNo" runat="server" Text="#"></asp:Label>--%>
                    <asp:Label ID="LblActualNo" runat="server" Text="#"></asp:Label>
                </td>
                <td align="right">
                    &nbsp;
                </td>
                <td>
                    <b><span class="normalTextSmallerBold">Deposit Slip Amt:</span></b>
                    <asp:Label ID="LblSlipAmt" runat="server" Text="#"></asp:Label>
                </td>
                <td align="right">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td colspan="6" valign="top">
                    ___________________________________________________________________________________________________________________________________________________________________________
                </td>
            </tr>
            <%--  <table width="1005"  cellpadding="0" cellspacing="0">--%>
            <table border="1" cellpadding="0" align="center" cellspacing="0" width="80%">
                <tr>
                    <td colspan="10">
                        <tr bgcolor="#D8D8D8">
                            <td class="style7">
                                <b>Denomination</b>
                            </td>
                            <td class="style1">  <%--Added on 10/01/2017.--%>
                                <b>2000</b>
                            </td>
                            <td class="style1">
                                <b>1000</b>
                            </td>
                            <td class="style2">
                                <b>500</b>
                            </td>
                             <td class="style2">
                                <b>200</b>
                            </td>
                            <td class="style3">
                                <b>100</b>
                            </td>
                            <td class="style4">
                                <b>50</b>
                            </td>
                            <td class="style3">
                                <b>20</b>
                            </td>
                            <td class="style5">
                                <b>10</b>
                            </td>
                            <td class="style5">
                                <b>5</b>
                            </td>
                            <td class="style6">
                                No. of Pieces
                            </td>
                            <td>
                                Total Amt.
                            </td>
                        </tr>
                        <tr>
                            <td class="style7">
                                <b><span class="normalTextSmallerBold">Mutilated(M):</span></b>
                            </td>
                            <td class="style1">       <%--Added on 10/01/2017.--%>
                                <asp:TextBox runat="server" ID="Text2000M" Width="80px" TabIndex="1" MaxLength="9"
                                    CssClass="fr8" Height="22px"></asp:TextBox>
                            </td>
                            <td class="style1">
                                <asp:TextBox runat="server" ID="Text1000M" Width="80px" TabIndex="1" MaxLength="9"
                                    CssClass="fr8" Height="22px"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text500M" TabIndex="2" MaxLength="9" CssClass="fr8"
                                    Width="80px"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text200M" TabIndex="2" MaxLength="9" CssClass="fr8"
                                    Width="80px"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text100M" Width="80px" MaxLength="9" TabIndex="3"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style4">
                                <asp:TextBox runat="server" ID="Text50M" Width="80px" MaxLength="9" TabIndex="4"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text20M" Width="80px" MaxLength="9" TabIndex="5"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text10M" TabIndex="6" MaxLength="9" CssClass="fr8"
                                    Height="22px" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text5M" TabIndex="6" MaxLength="9" CssClass="fr8"
                                    Height="22px" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style6">
                                <asp:TextBox runat="server" ReadOnly="true" ID="TextBoxMNotes" MaxLength="9" Width="100px"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox runat="server" ReadOnly="true" ID="TextBoxMAmt" Width="100px" CssClass="fr8"
                                    Style="margin-left: 0px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style7">
                                <b><span class="normalTextSmallerBold">CounterFiet(F):</span></b>
                            </td>
                             <td class="style1">        <%--Added on 10/01/2017.--%>
                                <asp:TextBox runat="server" ID="Text2000C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style1">
                                <asp:TextBox runat="server" ID="Text1000C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text500C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text200C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text100C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style4">
                                <asp:TextBox runat="server" ID="Text50C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text20C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text10C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text5C" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style6">
                                <asp:TextBox runat="server" ID="TextBoxNotesF" MaxLength="9" Width="100px" ReadOnly="true"
                                    CssClass="fr8" Height="22px"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox runat="server" ID="TextBoxAmtF" ReadOnly="true" MaxLength="9" Width="100px"
                                    CssClass="fr8" Height="22px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style7">
                                <b><span class="normalTextSmallerBold">Short:</span></b>
                                <%--    <asp:RadioButton ID="RDShort" GroupName="RD" AutoPostBack="true" runat="server" Text="Short"  Font-Bold="true" />--%>
                            </td>
                             <td class="style1">         <%--Added on 10/01/2017.--%>
                                <asp:TextBox runat="server" ID="Text2000s" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style1">
                                <asp:TextBox runat="server" ID="Text1000s" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text500s" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                             <td class="style2">
                                <asp:TextBox runat="server" ID="Text200s" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text100s" MaxLength="9" CssClass="fr8" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style4">
                                <asp:TextBox runat="server" ID="Text50s" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text20s" MaxLength="9" CssClass="fr8" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text10s" MaxLength="9" Width="80px" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text5s" MaxLength="9" Width="80px" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style6">
                                <asp:TextBox runat="server" ReadOnly="true" ID="TextBoxNotes" MaxLength="9" Width="100px"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox runat="server" ID="TextBoxAmts" MaxLength="9" ReadOnly="true" Width="100px"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style7">
                                <b><span class="normalTextSmallerBold">Excess:</span></b>
                                <%--    <asp:RadioButton ID="RDExcess" GroupName="RD" AutoPostBack="true" runat="server" Font-Bold="true"    Text="Excess" />--%>
                            </td>
                            <td class="style1">         <%--Added on 10/01/2017.--%>
                                <asp:TextBox runat="server" ID="Text2000e" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style1">
                                <asp:TextBox runat="server" ID="Text1000e" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text500e" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style2">
                                <asp:TextBox runat="server" ID="Text200e" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text100e" MaxLength="9" CssClass="fr8" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style4">
                                <asp:TextBox runat="server" ID="Text50e" Width="80px" MaxLength="9" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style3">
                                <asp:TextBox runat="server" ID="Text20e" MaxLength="9" CssClass="fr8" Width="80px"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text10e" MaxLength="9" Width="80px" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style5">
                                <asp:TextBox runat="server" ID="Text5e" MaxLength="9" Width="80px" CssClass="fr8"></asp:TextBox>
                            </td>
                            <td class="style6">
                                <asp:TextBox runat="server" ID="TextBoxNotee" MaxLength="9" ReadOnly="true" Width="100px"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox runat="server" ID="TextBoxAmtExcess" MaxLength="9" ReadOnly="true" Width="100px"
                                    CssClass="fr8"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="style7">
                                <b><span class="normalTextSmallerBold">Remarks:</span></b>
                            </td>
                            <td colspan="3">
                                <asp:TextBox ID="TxtRemarks" MaxLength="500" Height="97px" TextMode="MultiLine" runat="server"
                                    Width="249px"></asp:TextBox>
                            </td>
                            <td valign="bottom" class="style4">
                                &nbsp;
                            </td>
                            <td valign="top" class="style3">
                                &nbsp;
                            </td>
                            <td valign="top" class="style5">
                                <br />
                            </td>
                            <td valign="top" class="style6">
                                <b><span class="normalTextSmallerBold">Total:</span></b>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtdsnote" runat="server" CssClass="fr8" ReadOnly="true" Width="100px"></asp:TextBox>
                            </td>
                            <td valign="top">
                                <asp:TextBox ID="txtdsnoteamt" runat="server" CssClass="fr8" Height="22px" ReadOnly="true"
                                    Width="100px"></asp:TextBox>
                            </td>
                        </tr>
                    </td>
                </tr>
            </table>
            <tr>
                <td>
                    &nbsp;
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Button ID="BtnSubmit" runat="server" Text="Submit" Width="61px" />
                    <input id="btnclose" type="button" value="Close" accesskey="c" onclick="javascript:window.close();" />
                    <input id="BtnUpdate" value="Update" type="submit" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Label ID="LblMsg" Visible="false" runat="server" Text="#"></asp:Label>
                </td>
                <td>
                </td>
            </tr>
            <%-- </table></td></tr>--%>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>
<p>
    &nbsp;</p>
