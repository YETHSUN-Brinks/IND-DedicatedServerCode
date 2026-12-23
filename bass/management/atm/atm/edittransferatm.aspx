<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.edittransferatm" CodeFile="edittransferatm.aspx.vb"  MasterPageFile="~/MPBASSMain.master"%>
<%@ Register TagPrefix="BA" TagName="PagePosition" src="~/UserControls/pagecount.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Machine/Stop
                &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Transfer Atm</font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Cash Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlcachbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')"><img
                    alt="Add New Cash Branch" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator15" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcachbranch"
                        ErrorMessage="Please select branch" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="Rangevalidator1" ControlToValidate="ddlcachbranch" CssClass="normalTextSmaller"
                            Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select cash branch"
                            MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Customer <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlcust" DataValueField="customerid" DataTextField="customername"
                    runat="server" CssClass="fr2" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../cust/cust/editcustomer.aspx?flg=3&amp;su=')"><img
                    alt="Add New Customer" src="../../../images/new.gif" border="0"></a><asp:RangeValidator
                        ID="rvcust" ControlToValidate="ddlcust" CssClass="normalTextSmaller" Display="Dynamic"
                        EnableClientScript="True" ErrorMessage="Please select customer" MaximumValue="9999999"
                        MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Id <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtatmcode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox><asp:RequiredFieldValidator
                    ID="rfvid" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtatmcode"
                    ErrorMessage="Please enter atm number" Display="Dynamic"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Address <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtaddress" runat="server" CssClass="fr2" MaxLength="50" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox><asp:RequiredFieldValidator ID="rfvaddress"
                        runat="server" ControlToValidate="txtaddress" CssClass="normalTextSmaller" ErrorMessage="Please enter address"
                        Display="Dynamic"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Location<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlloc" DataValueField="locationid" AutoPostBack="True" DataTextField="locationname"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/aloca/editatmlocation.aspx?flg=3&amp;su=')"><img
                    alt="Add New Location" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator14" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlloc"
                        ErrorMessage="Please select Location" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvloc" ControlToValidate="ddlloc" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select location" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Landmark<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlland" runat="server" CssClass="fr2" DataTextField="atmlandmarkname"
                    DataValueField="atmlandmarkid">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/aland/editatmlandmark.aspx?flg=3&amp;su=')"><img
                    alt="Add New landmark" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator25" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlland"
                        ErrorMessage="Please select landmark" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvland" ControlToValidate="ddlland" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select landmark" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Country <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlcountry" runat="server" CssClass="fr2" DataValueField="countryid"
                    DataTextField="countryname" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../general/country/editcountry.aspx?flg=3&amp;su=')"><img
                    alt="Add New Country" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator13" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlstate"
                        ErrorMessage="Please select country" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvcountry" ControlToValidate="ddlcountry" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select country" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Zone <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlzone" runat="server" CssClass="fr2" DataValueField="zoneid"
                    DataTextField="zonename" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../general/zone/editzone.aspx?flg=3&amp;su=')"><img
                    alt="Add New Zone" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator29" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlzone"
                        ErrorMessage="Please select zone" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvzone" ControlToValidate="ddlzone" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select zone" MaximumValue="9999999"
                            MinimumValue="1" runat="server"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">State <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlstate" runat="server" CssClass="fr2" DataValueField="stateid"
                    DataTextField="statename" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../general/state/editstate.aspx?flg=3&amp;su=')"><img
                    alt="Add New State" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator3" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlstate"
                        ErrorMessage="Please select state" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvstate" ControlToValidate="ddlstate" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select state" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">City <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlcity" runat="server" CssClass="fr2" DataValueField="cityid"
                    DataTextField="cityname">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')"><img
                    alt="Add New City" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="rfvcity" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcity"
                        ErrorMessage="Please select City " Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvcity" ControlToValidate="ddlcity" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select city" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Pin Code <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtpincode" runat="server" CssClass="fr2" MaxLength="6"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtpincode"
                    ErrorMessage="Please enter pin code" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                        ID="rvpincode" Type="Integer" runat="server" CssClass="normalTextSmaller" MinimumValue="100001"
                        MaximumValue="999999" ErrorMessage="Please enter proper Pincode" ControlToValidate="txtpincode"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Telephone No. <font color="red"><b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txttelephone" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Fax No. <font color="red"><b></b></font></span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtfaxno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">FLM Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataValueField="branchid"
                    DataTextField="branchname" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')"><img
                    alt="Add New Flm Branch" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator8" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlbranch"
                        ErrorMessage="Please select flm branch" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvbranch" ControlToValidate="ddlbranch" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select flm branch" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Route No<font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlroute" DataTextField="routeno" DataValueField="routeid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../branch/route/editroute.aspx?flg=3&amp;su=')"><img
                    alt="Add New Route" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator7" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlroute"
                        ErrorMessage="Please select route" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvroute" ControlToValidate="ddlroute" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select route" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Response Zone<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlrzone" DataTextField="responsezone" DataValueField="responsezoneid"
                    runat="server" CssClass="fr2">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../cust/custrepzone/editcustresponsezone.aspx?flg=3&amp;su=')"><img
                    alt="Add New Response Zone" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="rfrzone" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlrzone"
                        ErrorMessage="Please select response zone" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="Rangevalidator2" ControlToValidate="ddlrzone" CssClass="normalTextSmaller"
                            Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select response zone"
                            MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Dist K.M.from Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtbrdist" runat="server" CssClass="fr2" MaxLength="9"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator28" runat="server" ControlToValidate="txtbrdist" ErrorMessage="Please enter distance"
                    CssClass="normalTextSmaller" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                        ID="rvbrdist" ControlToValidate="txtbrdist" CssClass="normalTextSmaller" Display="Dynamic"
                        EnableClientScript="True" ErrorMessage="Please enter distance greater than 0"
                        MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Nearest Atm and Dist K.M.<font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlatm" runat="server" CssClass="fr2" DataTextField="atmnumber"
                    DataValueField="atmid">
                </asp:DropDownList>&nbsp;<asp:TextBox ID="txtdist" runat="server" CssClass="fr2"
                    MaxLength="9"></asp:TextBox><asp:RangeValidator ID="rvatm" ControlToValidate="ddlatm"
                        CssClass="normalTextSmaller" Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select atm number"
                        MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator><asp:RequiredFieldValidator
                            ID="rfvatm" ControlToValidate="txtdist" CssClass="normalTextsmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please enter the Dist. Km" runat="server"></asp:RequiredFieldValidator><asp:RangeValidator
                                ID="rfdist" ControlToValidate="txtdist" CssClass="normalTextSmaller" Display="Dynamic"
                                EnableClientScript="True" ErrorMessage="Please enter distance greater than 0"
                                MaximumValue="9999999" MinimumValue="1" runat="server"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Model <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlatmmodel" runat="server" CssClass="fr2" DataTextField="atmmodel"
                    DataValueField="atmmodelid" AutoPostBack="True">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/amodel/editatmmodel.aspx?flg=3&amp;su=')"><img
                    alt="Add New Atm Model" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator16" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlatmmodel"
                        ErrorMessage="Please select model" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvmodel" ControlToValidate="ddlatmmodel" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select atm model" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Model Series <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlmseries" runat="server" CssClass="fr2" DataValueField="atmmodelseriesid"
                    DataTextField="atmseries">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/amsrs/editatmmseries.aspx?flg=3&amp;su=')"><img
                    alt="Add New Model Series" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator12" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlmseries"
                        ErrorMessage="Please select atm model series" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvseries" ControlToValidate="ddlmseries" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select atm model series" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Machine Type <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlmac" runat="server" CssClass="fr2" DataValueField="atmMachineTypeid"
                    DataTextField="atmMachineType">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/amachine/editatmmachinetype.aspx?flg=3&amp;su=')"><img
                    alt="Add New Atm MAchine" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="rfvmac" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlmac"
                        ErrorMessage="Please select Atm Machine Type" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvmac" ControlToValidate="ddlmac" CssClass="normalTextsmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select Atm Machine Type" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Switch Network <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlnetwork" runat="server" CssClass="fr2" DataValueField="networkid"
                    DataTextField="networkname">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')"><img
                    alt="Add New Switch Network" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator17" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlnetwork"
                        ErrorMessage="Please select switch network" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvswitch" ControlToValidate="ddlnetwork" CssClass="normalTextsmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select switch network" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Manufacturer <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlmanu" runat="server" CssClass="fr2" DataTextField="atmManufacturer"
                    DataValueField="atmManufacturerid">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../atm/amanuf/editatmmanufacturer.aspx?flg=3&amp;su=')"><img
                    alt="Add New Atm MAnufacturer" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator18" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlmanu"
                        ErrorMessage="Please select manufacturer" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvmanu" ControlToValidate="ddlmanu" CssClass="normalTextsmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select manufacturer" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Technical Company <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddltech" runat="server" CssClass="fr2" DataValueField="techCompanyid"
                    DataTextField="techCompanyName">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../techcomp/techcomp/edittechcompany.aspx?flg=3&amp;su=')"><img
                    alt="Add New Technical Company" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator30" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddltech"
                        ErrorMessage="Please select technical company" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvtech" ControlToValidate="ddltech" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select technical company" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Alarm Company <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlalarmcompany" runat="server" CssClass="fr2" DataValueField="alarmCompanyid"
                    DataTextField="alarmCompanyName">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../alarmcomp/alarmcomp/editalarmcompany.aspx?flg=3&amp;su=')"><img
                    alt="Add New Alarm Company" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator19" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlalarmcompany"
                        ErrorMessage="Please select alarm company" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvalarm" ControlToValidate="ddlalarmcompany" CssClass="normalTextSmaller"
                            Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select alarm company"
                            MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Alarm <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:RadioButton ID="alarmy" runat="server" CssClass="normalTextSmaller" Text="Yes"
                    Checked="True" GroupName="radio" Enabled="True"></asp:RadioButton><asp:RadioButton
                        ID="alarmn" runat="server" CssClass="normalTextSmallerBold" Text="No" GroupName="radio">
                    </asp:RadioButton></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Machine Sr. Number <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtmsrno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator20" runat="server" ControlToValidate="txtmsrno" ErrorMessage="Please enter machine serial number"
                    CssClass="normalTextSmaller" Display="Dynamic"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Upper Lock <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                &nbsp;<asp:RadioButton ID="rbumhlock" runat="server" CssClass="normalTextSmallerBold"
                    Text="MH" GroupName="upperlock" Checked="True"></asp:RadioButton>&nbsp;<asp:RadioButton
                        ID="rbusnglock" runat="server" CssClass="normalTextSmallerBold" Text="SNG" GroupName="upperlock">
                    </asp:RadioButton>&nbsp;<asp:RadioButton ID="rbufixed" runat="server" CssClass="normalTextSmallerBold"
                        Text="Fixed" GroupName="upperlock"></asp:RadioButton></td>
        </tr>
        <asp:Panel ID="panel1" runat="server" Visible="True">
            <tr>
                <td valign="top" align="left" width="25%">
                </td>
                <td valign="top">
                    <span class="normalTextSmallerBold">Route</span> &nbsp;
                    <asp:RadioButton ID="rbroutef" runat="server" CssClass="normalTextSmallerBold" GroupName="rf"
                        Text="F"></asp:RadioButton>&nbsp;
                    <asp:RadioButton ID="rbrouter" runat="server" CssClass="normalTextSmallerBold" GroupName="rf"
                        Text="R"></asp:RadioButton></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <span class="normalTextSmallerBold">FLM</span>&nbsp;&nbsp;&nbsp;
                    <asp:RadioButton ID="rbflmf" runat="server" CssClass="normalTextSmallerBold" Enabled="False"
                        GroupName="fr" Text="F"></asp:RadioButton>&nbsp;
                    <asp:RadioButton ID="rbflmr" runat="server" CssClass="normalTextSmallerBold" Enabled="False"
                        GroupName="fr" Text="R"></asp:RadioButton></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtupperlocksrno" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvulock" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Please enter upper lock no" ControlToValidate="txtupperlocksrno"
                        EnableClientScript="True" Enabled="False"></asp:RequiredFieldValidator></td>
            </tr>
        </asp:Panel>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Lower Lock <font color="red"><b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:CheckBox ID="cbislower" runat="server"></asp:CheckBox>&nbsp;
                <div id="d1">
                    <asp:RadioButton ID="rblmhlock" runat="server" CssClass="normalTextSmallerBold" Text="MH"
                        GroupName="lowerlock"></asp:RadioButton>
                    &nbsp;<asp:RadioButton ID="rblsnglock" runat="server" CssClass="normalTextSmallerBold"
                        Text="SNG" GroupName="lowerlock"></asp:RadioButton>
                    &nbsp;<asp:RadioButton ID="rblfixed" runat="server" CssClass="normalTextSmallerBold"
                        Text="Fixed" GroupName="lowerlock"></asp:RadioButton>
                </div>
            </td>
        </tr>
        <tr>
            <td style="height: 7px" valign="top" align="left" width="25%">
            </td>
            <td style="height: 7px" valign="top">
                <span class="normalTextSmallerBold">Route</span>&nbsp;
                <div id="dvlrf">
                    <asp:RadioButton ID="rblroutef" runat="server" CssClass="normalTextSmallerBold" GroupName="lrf"
                        Text="F"></asp:RadioButton>&nbsp;
                    <asp:RadioButton ID="rblrouter" runat="server" CssClass="normalTextSmallerBold" GroupName="lrf"
                        Text="R"></asp:RadioButton></div>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <span class="normalTextSmallerBold">FLM</span>&nbsp; &nbsp;&nbsp;
                <div id="dvlrfl">
                    <asp:RadioButton ID="rblflmf" runat="server" CssClass="normalTextSmallerBold" Enabled="False"
                        GroupName="lrf1" Text="F"></asp:RadioButton>&nbsp;
                    <asp:RadioButton ID="rblflmr" runat="server" CssClass="normalTextSmallerBold" Enabled="False"
                        GroupName="lrf1" Text="R"></asp:RadioButton></div>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
            </td>
            <td valign="top">
                <asp:TextBox ID="txtlowerlocksrno" runat="server" CssClass="fr2" MaxLength="50" Enabled="False"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvllock" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Enter Lower Lock no" ControlToValidate="txtlowerlocksrno"
                    EnableClientScript="True" Enabled="False"></asp:RequiredFieldValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Status <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlstatus" runat="server" CssClass="fr2" DataValueField="statusid"
                    DataTextField="statusname" Enabled="False">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../general/status/editstatus.aspx?flg=3&amp;su=')"><img
                    alt="Add New Status" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator10" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlstatus"
                        ErrorMessage="Please select status" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvstatus" ControlToValidate="ddlstatus" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select status" MinimumValue="1"
                            MaximumValue="9999999" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Site <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlsite" runat="server" CssClass="fr2" DataValueField="atmsiteid"
                    DataTextField="atmsite">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../servicecode/atmsite/editatmsite.aspx?flg=3&amp;su=')"><img
                    alt="Add New atm site" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator22" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlsite"
                        ErrorMessage="Please select Site name" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvsite" ControlToValidate="ddlsite" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select site name" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Service <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlservice" runat="server" CssClass="fr2" DataValueField="servicetypeid"
                    DataTextField="servicetype">
                </asp:DropDownList>&nbsp;<a href="javascript:GetUrl('../../servicecode/service/editservice.aspx?flg=3&amp;su=')"><img
                    alt="Add New Service" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator23" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlservice"
                        ErrorMessage="Please select Service" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvservice" ControlToValidate="ddlservice" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select service" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddltimezone" runat="server" CssClass="fr2" DataValueField="timezoneid"
                    DataTextField="timezone">
                </asp:DropDownList>&nbsp;<a href="../../general/timezone/edittimezone.aspx?flg=1"><img
                    alt="Add New Time Zone" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator24" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddltimezone"
                        ErrorMessage="Please select time zone" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="rvtime" ControlToValidate="ddltimezone" CssClass="normalTextSmaller" Display="Dynamic"
                            EnableClientScript="True" ErrorMessage="Please select time zone" MaximumValue="9999999"
                            MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">ATM Reason <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlreason" runat="server" CssClass="fr2" DataValueField="reasonid"
                    DataTextField="reason">
                </asp:DropDownList>&nbsp;<a href="../../general/timezone/edittimezone.aspx?flg=1"><img
                    alt="Add New ATM Reason" src="../../../images/new.gif" border="0"></a><asp:RequiredFieldValidator
                        ID="rfvreason" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlreason"
                        ErrorMessage="Please select ATM Reason" Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator
                            ID="Rangevalidator3" ControlToValidate="ddlreason" CssClass="normalTextSmaller"
                            Display="Dynamic" EnableClientScript="True" ErrorMessage="Please select ATM Reason"
                            MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Alert Monitored Call <font color="red"><b></b></font>
                </span>
            </td>
            <td valign="top">
                <asp:TextBox ID="txtAlertMonitoredCall" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RangeValidator
                    ID="rvcalls" ControlToValidate="txtAlertMonitoredCall" CssClass="normalTextSmaller"
                    Display="Dynamic" EnableClientScript="True" ErrorMessage="Please enter no of calls greater than 1"
                    MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Within days <font color="red"><b></b></font></span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtwithindays" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RangeValidator
                    ID="rfwithdays" ControlToValidate="txtwithindays" CssClass="normalTextSmaller"
                    Display="Dynamic" EnableClientScript="True" ErrorMessage="Please enter withing days greater than 1"
                    MaximumValue="9999999" MinimumValue="1" runat="server" Type="Integer"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Taken Over Date"></asp:Label><span
                    class="normalTextSmallerBold"><font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                    ID="Requiredfieldvalidator26" runat="server" ControlToValidate="txtstatusdate"
                    ErrorMessage="Please enter date" CssClass="normalTextSmaller" Display="Dynamic"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                        ID="revsdate" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtstatusdate"
                        ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                        ErrorMessage="Please enter proper start date Ex. 01/02/2005" Display="Dynamic"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="500" Rows='4'
                    Width='320' TextMode="MultiLine"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server">Modified On</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox></td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                    DisplayMode="BulletList" HeaderText="We have found following Errors" ShowSummary="True"
                    EnableClientScript="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td width="24%">
                            &nbsp;</td>
                        <td valign="top" align="left">
                            <input id="lbsubmit" type="submit" value="Submit" name="lbsubmit" runat="server"
                                accesskey="S">&nbsp;<input id="lbSave" accesskey="E" type="submit" value="Submit &amp; Exit"
                                    name="lbSave" runat="server">&nbsp;<input id="lbapprove" accesskey="A" type="submit"
                                        value="Submit &amp; Approve" name="lbapprove" runat="server">&nbsp;<input id="btnclose"
                                            accesskey="C" runat="server" type="button" value="Cancel"></td>
                        <td>
                            &nbsp;</td>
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>are required fields</span></td>
        </tr>
        <tr>
            <td valign="top" colspan="2" height="215">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit : <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Submit And Exit : <b>ALT+E ;</b></span>&nbsp;<span class="normalTextsmaller">Submit
                        &amp; Approve : <b>ALT+A ;</b></span>&nbsp;<span class="normalTextSmaller">Cancel :
                            <b>ALT+C</b></span></td>
        </tr>
    </table>
</asp:Content>
