<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editstops" MaintainScrollPositionOnPostback="true"
    MasterPageFile="~/MPBASSMain.master" CodeFile="editstops.aspx.vb" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="CPH1">

    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                border="0">&nbsp;Machine/Stop &nbsp;<img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
                    border="0">&nbsp;Edit Stop Details </font>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">


    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <script type="text/javascript">

        $(function () {
            $(".datepicker").datepicker({ dateFormat: "dd/mm/yy" });
        });

       

        function CustomValidatorCommodityType_ClientValidate(source, args) {
            if (document.getElementById("<%= rdoCommodityCash.ClientID %>").checked || document.getElementById("<%= rdoCommodityCheque.ClientID %>").checked || document.getElementById("<%= rdoCommodityBoth.ClientID %>").checked || document.getElementById("<%= rdoCommodityOther.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }
        function CustomValidator1_ClientValidate(source, args) {
            if (document.getElementById("<%= rdbyes.ClientID %>").checked || document.getElementById("<%= rdbno.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }


        function CustomValidator5_ClientValidate(source, args) {
            if (document.getElementById("<%= rdoMHA.ClientID %>").checked || document.getElementById("<%= rdoNONMHA.ClientID %>").checked || document.getElementById("<%= rdoMHA_NA.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }

        function CustomValidator6_ClientValidate(source, args) {
            if (document.getElementById("<%= Rbloosecashyes.ClientID %>").checked || document.getElementById("<%= Rbloosecashno.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }


        function CustomValidator4_ClientValidate(source, args) {
            if (document.getElementById("<%= rdoStaticQRCode.ClientID %>").checked || document.getElementById("<%= rdoDynamicQRCode.ClientID %>").checked || document.getElementById("<%= rdoNAQRCode.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }

        function CustomValidator2_ClientValidate(source, args) {
            if (document.getElementById("<%= rdoOTPYes.ClientID %>").checked || document.getElementById("<%= rdoOTPNo.ClientID %>").checked || document.getElementById("<%= rdoOTPNA.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }

        function CustomValidator3_ClientValidate(source, args) {
            if (document.getElementById("<%= rdoCVYes.ClientID %>").checked || document.getElementById("<%= rdoCVNo.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }

        function CustomValidator4_ClientValidate(source, args) {
            if (document.getElementById("<%= rboMBCBundelYES.ClientID %>").checked || document.getElementById("<%= rboMBCBundelNO.ClientID %>").checked) {
                args.IsValid = true;
            }
            else {
                args.IsValid = false;
            }

        }

  function CustomValidator47_ClientValidate(source, args) {

      var stopTypeList = document.getElementById('<%= rbstoptype.ClientID %>');
      var selectedStopTypeId = null;

      if (stopTypeList) {
          var inputs = stopTypeList.getElementsByTagName("input");
          for (var i = 0; i < inputs.length; i++) {
              if (inputs[i].checked) {
                  selectedStopTypeId = inputs[i].value;
                  break;
              }
          }
      }

      if (selectedStopTypeId === "2" || selectedStopTypeId === "3" || selectedStopTypeId === "7") {
          var shopIdTextBox = document.getElementById('<%= textboxshopid.ClientID %>');
         args.IsValid = shopIdTextBox && shopIdTextBox.value.trim() !== "";
     } else {
         args.IsValid = true;
     }

  }

    </script>
    <style type="text/css">
        .ui-widget-header {
            border: 1px solid #aaaaaa;
            background: #cccccc /*{bgColorHeader}*/ url(images/ui-bg_highlight-soft_75_cccccc_1x100.png) /*{bgImgUrlHeader}*/ 50% /*{bgHeaderXPos}*/ 50% /*{bgHeaderYPos}*/ repeat-x /*{bgHeaderRepeat}*/;
            color: #222222 /*{fcHeader}*/;
            padding: 5px;
            font-weight: bold;
        }

        .dropdownRule {
            min-width: 150px;
        }

        .ui-helper-clearfix {
            zoom: 1;
        }

        span.BoldText {
            font-weight: 600;
        }

        .ui-dialog .ui-dialog-titlebar-close {
            position: absolute;
            right: .3em;
            top: 50%;
            width: 19px;
            margin: -10px 0 0 0;
            padding: 1px;
            height: 18px;
        }

        .ui-widget-header a {
            color: #222222 /*{fcHeader}*/;
        }

        .table-bordered > tbody > tr > td, .table-bordered > tbody > tr > th, .table-bordered > thead > tr > td, .table-bordered > thead > tr > th {
            border: 1px solid #ddd;
            FONT-SIZE: 0.8em;
            border-spacing: 0px !important;
        }

        .table-bordered > thead > tr > th {
            FONT-SIZE: 0.7em;
            FONT-WEIGHT: 600;
            border-spacing: 0px !important;
        }

        #overlay {
            position: fixed;
            height: 100%;
            width: 100%;
            top: 0;
            right: 0;
            z-index: 999;
            bottom: 0;
            left: 0;
            background: rgba(0,0,0,0.8);
            display: none;
        }

        #popup {
            max-width: 1000px;
            width: 80%;
            max-height: 300px;
            height: 80%;
            padding: 10px;
            position: relative;
            background: #fff;
            margin: 10% auto;
        }

        #close {
            position: absolute;
            margin-right: 5px;
            font-size: 1em;
            font-weight: 600;
            right: 10px;
            cursor: pointer;
            color: #000;
        }

        .ui-helper-clearfix:before, .ui-helper-clearfix:after {
            content: "";
            display: table;
        }

        .ui-dialog .ui-dialog-title {
            float: left;
            margin: .1em 16px .1em 0;
        }

        .ui-dialog .ui-dialog-titlebar {
            padding: .4em 1em;
            position: relative;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" runat="server" ContentPlaceHolderID="CPH2">
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tbody>
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Billing Customer<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlbillingcust" runat="server" CssClass="fr2" DataTextField="billtocustomer"
                        DataValueField="billtocustomerid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp;
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator4" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlbillingcust" ErrorMessage="Please select Billing Customer name"
                        Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeValidator8"
                            runat="server" CssClass="normaltextsmaller" ControlToValidate="ddlbillingcust"
                            ErrorMessage="Please select Billing Customer" Display="Dynamic" EnableClientScript="True"
                            MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr runat="server" id="rowTransferFromBranch" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Transfer From Branch<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlTransferFromBranch" Enabled="false" runat="server" CssClass="fr2" DataTextField="branchname"
                        DataValueField="branchid">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label runat="server" ID="lblBranch"></asp:Label>
                        <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlbranchname" runat="server" CssClass="fr2" DataTextField="branchname" OnSelectedIndexChanged="ddlbranchname_SelectedIndexChanged"
                        DataValueField="branchid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../branch/branch/editbranch.aspx?flg=3&amp;su=')">
                        <img alt="Add New Branch" src="../../../images/new.gif" border="0"></a>
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator14" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlbranchname" ErrorMessage="Please select Branch name" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="rvbranch" runat="server" CssClass="normaltextsmaller" ControlToValidate="ddlbranchname"
                        ErrorMessage="Please select branch" Display="Dynamic" EnableClientScript="True"
                        MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>

            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Servicing Branch Name<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlservicingBranch" runat="server" CssClass="fr2" DataTextField="branchname"
                        Enabled="false" DataValueField="branchid" AutoPostBack="true">
                    </asp:DropDownList>
                    &nbsp;<asp:HiddenField ID="hdnservicingBranch" runat="server" />
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator6" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlservicingBranch" ErrorMessage="Please select servicing Branch name"
                        Display="Dynamic"></asp:RequiredFieldValidator><asp:RangeValidator ID="RangeValidator13"
                            runat="server" CssClass="normaltextsmaller" ControlToValidate="ddlservicingBranch"
                            ErrorMessage="Please select servicing branch" Display="Dynamic" EnableClientScript="True"
                            MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Servicing Branch State <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlservicingbranchGSTState" runat="server" DataTextField="statename"
                        DataValueField="stateid" CssClass="fr2" Enabled="False">
                    </asp:DropDownList>
                    <asp:HiddenField ID="hdnservicingbranchGSTState" runat="server" />
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator7" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlservicingbranchGSTState" ErrorMessage="Servicing Branch GST state is not configured"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:RangeValidator ID="RangeValidator15" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="Servicing Branch GST state is not configured"
                        ControlToValidate="ddlservicingbranchGSTState" Type="Integer" MinimumValue="1"
                        MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer Name<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlcitcustomer" runat="server" CssClass="fr2" DataTextField="customername"
                        DataValueField="customerid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../citcust/editbilltocustomer.aspx?flg=3&amp;su=')">
                        <img alt="Add New Customer" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="rfcitcust" runat="server" CssClass="normaltextsmaller" ControlToValidate="ddlcitcustomer"
                        ErrorMessage="Please select the customer" Display="Dynamic" EnableClientScript="True"
                        MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>

            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Stop Type <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:RadioButtonList CssClass="normalTextSmallerBold" AutoPostBack="true"
                        RepeatColumns="4" ID="rbstoptype" runat="server" DataTextField="stoptypename"
                        DataValueField="stoptypeid">
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Sub Stop Type <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:RadioButtonList CssClass="normalTextSmallerBold" AutoPostBack="true"
                        RepeatColumns="4" ID="rbsubstoptype" runat="server" DataTextField="substoptype"
                        DataValueField="substoptypeid">
                    </asp:RadioButtonList>
                    <asp:RequiredFieldValidator ID="RequiredfieldvalidatorSubStopType" runat="server"
                        CssClass="normalTextSmaller" ControlToValidate="rbsubstoptype" ErrorMessage="Please select Sub Stop Type"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>

            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer Type <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButtonList CssClass="normalTextSmallerBold" AutoPostBack="true"
                        RepeatColumns="6" ID="RadioBtnType" runat="server">
                    </asp:RadioButtonList>
                    <asp:RequiredFieldValidator ID="RequiredfieldvalidatorCustomerType" runat="server"
                        CssClass="normalTextSmaller" ControlToValidate="RadioBtnType" ErrorMessage="Please enter Customer Type"
                        Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Billing Stop Type<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlBillingStopType" runat="server" CssClass="fr2" DataTextField="billingstopname"
                        DataValueField="billingstopid" AutoPostBack="true">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../citcust/editbilltocustomer.aspx?flg=3&amp;su=')">
                        <img alt="Add New Billing Stop Type" src="../../../images/new.gif" border="0"></a><asp:RangeValidator
                            ID="RangeValidator10" runat="server" CssClass="normaltextsmaller" ControlToValidate="ddlBillingStopType"
                            ErrorMessage="Please select the Billing Stop Type" Display="Dynamic" EnableClientScript="True"
                            MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Stop Name <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtstopname" runat="server" CssClass="fr2" MaxLength="100"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtstopname"
                        ErrorMessage="Please enter Stop Name" Display="Dynamic"></asp:RequiredFieldValidator>
                    <asp:Label ID="Labellocationid" runat="server" Font-Bold="true" Text="Stop id :-  "
                        CssClass="normalTextSmaller"></asp:Label>
                    <asp:Label ID="txtlocationid" runat="server" ForeColor="red" Font-Bold="true" CssClass="normalTextSmaller"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer Code <font color="red"><b>
                        <br />
                        <br />
                    </b></font></span>
                    <asp:Label ID="lblClientCode" runat="server" Text="Client Code" Font-Bold="True"
                        Font-Size="XX-Small"></asp:Label>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtcustomerid" runat="server" CssClass="fr2" MaxLength="300" Enabled="false"></asp:TextBox>
                    <asp:CheckBoxList ID="lstclientcode" CssClass="normalTextSmallerBold" runat="server"
                        RepeatDirection="Horizontal" RepeatColumns="5" AutoPostBack="True">
                    </asp:CheckBoxList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer Sub Code <font color="red"><b></b></font>
                    </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtcustsubcode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Account No<font color="red"><b></b></font></span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtacno" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%" style="height: 24px">
                    <span class="normalTextSmallerBold">Hierarchy Code<font color="red"><b></b></font></span>
                </td>
                <td valign="top" style="height: 24px" bgcolor="#eeeeee">
                    <asp:TextBox ID="txthrcode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%" style="height: 24px">
                    <span class="normalTextSmallerBold">Dealer Code</span> <font color="red"><b><span runat="server" id="spanDealCodeStar">*</span></b></font>
                </td>
                <td valign="top" style="height: 24px">
                    <asp:TextBox ID="txtdealercode" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                    <asp:RequiredFieldValidator
                        ID="rfvDealerCode" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtdealercode" ErrorMessage="Please enter Dealer Code" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%" style="height: 25px">
                    <span class="normalTextSmallerBold">Distance Km <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" style="height: 25px" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtdistancekm" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidatordistkm" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtdistancekm" ErrorMessage="Please enter Distance Km" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="height: 24px" valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Location Name <font color="red"><b>*</b></font></span>
                </td>
                <td style="height: 24px" valign="top">
                    <asp:DropDownList ID="ddllocationname" runat="server" CssClass="fr2" DataTextField="locationname"
                        DataValueField="locationid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp;&nbsp; <a href="javascript:GetUrl('../../atm/aloca/editatmLocation.aspx?flg=3&amp;su=')">
                        <img alt="Add New Location" src="../../../images/new.gif" border="0"></a><asp:RangeValidator
                            ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddllocationname"
                            ErrorMessage="Please select Location Name" Display="Dynamic" MaximumValue="999999"
                            MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Location Address <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtlocationaddr" runat="server" CssClass="fr2" MaxLength="500" Rows="4"
                        Width="320" TextMode="multiline"></asp:TextBox><asp:RequiredFieldValidator ID="Requiredfieldvalidator1"
                            runat="server" CssClass="normalTextSmaller" ControlToValidate="txtlocationaddr"
                            ErrorMessage="Please enter Location address" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td style="height: 23px" valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Location LandMark <font color="red"><b>*</b></font>
                        <font color="red"></font></span>
                </td>
                <td style="height: 23px" valign="top">
                    <asp:DropDownList ID="ddlloclandmark" runat="server" CssClass="fr2" DataTextField="atmLandmarkname"
                        DataValueField="atmLandmarkid" AutoPostBack="true">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../atm/aland/editatmLandmark.aspx?flg=3&amp;su=')">
                        <img alt="Add New Land Mark" src="../../../images/new.gif" border="0">
                    </a>
                    <asp:RangeValidator ID="Rangevalidator5" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlloclandmark" ErrorMessage="Please select Location Land Mark"
                        Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <%-- Changes Start as on 13-02-2009 --%>
            <tr>
                <td style="height: 23px" valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Site Name <font color="red"><b>*</b></font> <font
                        color="red"></font></span>
                </td>
                <td style="height: 23px" valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlSiteName" runat="server" CssClass="fr2" DataTextField="atmsite"
                        DataValueField="atmsiteid">
                    </asp:DropDownList>
                    &nbsp;
                    <%--<a href="javascript:GetUrl('../../atm/aland/editatmLandmark.aspx?flg=3&amp;su=')">
                        <img alt="Add New Land Mark" src="../../../images/new.gif" border="0">
                    </a>--%>
                    <asp:RangeValidator ID="Rangevalidator9" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlSiteName" ErrorMessage="Please select Site Name" Display="Dynamic"
                        MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <%-- Changes End as on 13-02-2009 --%>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">City<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlcityname" runat="server" CssClass="fr2" DataTextField="cityname"
                        DataValueField="cityid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../general/city/editcity.aspx?flg=3&amp;su=')">
                        <img alt="Add New City" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="rvcityname" runat="server" CssClass="normalTextSmaller" ControlToValidate="ddlcityname"
                        ErrorMessage="Please select city" Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <%-- <tr>
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">State <font color="red"><b>*</b></font></span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                        <asp:DropDownList ID="ddlstate" runat="server" DataTextField="statename" DataValueField="stateid"
                            CssClass="fr2">
                        </asp:DropDownList>
                        &nbsp;<a href="javascript:GetUrl('../../general/state/editstate.aspx?flg=3&amp;su=')"><img
                            alt="Add New State" src="../../../images/new.gif" border="0"></a>
                        <asp:RangeValidator ID="RangeValidator13" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select state" ControlToValidate="ddlstate"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                    </td>
                </tr>--%>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">GST State <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlGSTState" runat="server" DataTextField="statename" DataValueField="stateid"
                        CssClass="fr2" Enabled="False">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="RangeValidator14" runat="server" CssClass="normalTextSmaller"
                        Display="Dynamic" ErrorMessage="GST state is not configured" ControlToValidate="ddlGSTState"
                        Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Commodity <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" >
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Cash"
                         ID="rdoCommodityCash" runat="server" Checked="true" GroupName="commodity"></asp:RadioButton>
                     <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Cheque"
                         ID="rdoCommodityCheque" runat="server" GroupName="commodity"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Cash/Cheque"
                        ID="rdoCommodityBoth" runat="server" GroupName="commodity"></asp:RadioButton>
                     <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Other"
                         ID="rdoCommodityOther" runat="server" GroupName="commodity"></asp:RadioButton>
                   <asp:CustomValidator ID="cmpCommodity" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select Commodity" ClientValidationFunction="CustomValidatorCommodityType_ClientValidate"></asp:CustomValidator>
                </td>
            </tr>
            <tr runat="server" id="CTR">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer State Code <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlCustomerState" runat="server" DataTextField="statename"
                        DataValueField="customerstateid" CssClass="fr2" Enabled="False" Width="187px">
                    </asp:DropDownList>
                    <%--<asp:RangeValidator ID="RangeValidator15" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select GST state" ControlToValidate="ddlGSTState"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>--%>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Service Group<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" >
                    <asp:DropDownList ID="ddlsrgroup" runat="server" CssClass="fr2" DataTextField="servicegroup"
                        DataValueField="servicegroupid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../servicecode/servicegrp/editservicegrp.aspx?flg=3&amp;su=')">
                        <img alt="Add New City" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlsrgroup" ErrorMessage="Please select Service Group" Display="Dynamic"
                        MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Service Sub Group<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlsrsubgrp" runat="server" CssClass="fr2" DataTextField="servicesubgroup"
                        DataValueField="servicesubgroupid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../servicecode/servicesubgrp/editservicesubgrp.aspx?flg=3&amp;su=')">
                        <img alt="Add New City" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlsrsubgrp" ErrorMessage="Please select Service Sub Group"
                        Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Service Type<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" >
                    <asp:DropDownList ID="ddlservicetype" AutoPostBack="true" OnSelectedIndexChanged="ddlservicetype_OnSelectedIndexChanged"
                        runat="server" CssClass="fr2" DataTextField="servicetype" DataValueField="servicetypeid">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../../servicecode/service/editservice.aspx?flg=3&amp;su=')">
                        <img alt="Add New City" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlservicetype" ErrorMessage="Please select Service Type"
                        Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Invoice Customer<font color="red"> <b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlinvoicecustomer" runat="server" CssClass="fr2" DataTextField="invoicecustomer"
                        DataValueField="invoicecustomerid" AutoPostBack="True">
                    </asp:DropDownList>
                    &nbsp; <a href="javascript:GetUrl('../InvoiceCustomer/editinvoicecustomer.aspx?flg=3&amp;su=')">
                        <img alt="Add New Customer" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="rvinvoicecustomer" runat="server" CssClass="normaltextsmaller"
                        ControlToValidate="ddlinvoicecustomer" Enabled="false" ErrorMessage="Please select the invoice customer"
                        Display="Dynamic" EnableClientScript="True" MaximumValue="9999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span id="spanBurial" runat="server" visible="false" class="normalTextSmallerBold">Burial
                        Account<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" >
                    <asp:DropDownList ID="ddlBurialAccount" Visible="false" runat="server" CssClass="fr2"
                        DataTextField="bankname" DataValueField="accountnumber">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="Rangevalidator11" Visible="false" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlBurialAccount" ErrorMessage="Please select Burial Account"
                        Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span id="spanBurialDepositType" runat="server" visible="false" class="normalTextSmallerBold">Deposit Type<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlBurialDepositType" Visible="false" runat="server" CssClass="fr2"
                        DataTextField="deposittypename" DataValueField="deposittypeid">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="Rangevalidator12" Visible="false" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlBurialDepositType" ErrorMessage="Please select Deposit type"
                        Display="Dynamic" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                </td>
            </tr>
            <%-- <tr>--%>
            <%--<td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Route </span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlroute" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                    </asp:DropDownList>--%>
            <%-- &nbsp; <a href="javascript:GetUrl('../../servicecode/service/editroute.aspx?flg=3&amp;su=')">
                        <img alt="Add New Route" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="Rangevalidator6" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlroute" ErrorMessage="Please select Route" Display="Dynamic"
                        MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>--%>
            <%--</td>
            </tr>--%>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Response Time Zone</span>
                </td>
                <td valign="top" >
                    <asp:DropDownList ID="ddlrzone" runat="server" DataTextField="responsezone" DataValueField="responsezoneid"
                        CssClass="fr2">
                    </asp:DropDownList>
                    &nbsp;&nbsp;<a href="javascript:GetUrl('../../cust/custrepzone/editcustresponsezone.aspx?flg=3&amp;su=')"><img
                        alt="Add New Response Zone" src="../../../images/new.gif" border="0"></a>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Switch Network <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlnetwork" runat="server" DataTextField="networkname" DataValueField="networkid"
                        CssClass="fr2">
                    </asp:DropDownList>
                    &nbsp;<a href="javascript:GetUrl('../../switch/switch/editnetwork.aspx?flg=3&amp;su=')"><img
                        alt="Add New Billing Customer/Switch Network" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="rvswitch" runat="server" CssClass="normalTextsmaller" Display="Dynamic"
                        ErrorMessage="Please select Billing Customer/Switch network" ControlToValidate="ddlnetwork"
                        Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Status <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" >
                    <asp:DropDownList ID="ddlstatus" runat="server" CssClass="fr2" DataTextField="statusname"
                        DataValueField="statusid" Enabled="false">
                    </asp:DropDownList>
                    <%--  &nbsp; <a href="javascript:GetUrl('../../Status/editstatus?flg=3&amp;su=')">
                        <img alt="Add New Status" src="../../../images/new.gif" border="0"></a>
                    <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlstatus" ErrorMessage="Please select Status" Display="Dynamic"
                        MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>--%>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Pincode <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtpincode" runat="server" CssClass="fr2" MaxLength="6"></asp:TextBox>
                    <%--<asp:RangeValidator
                        ID="rvpincode" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtpincode"
                        ErrorMessage="Please enter proper Pincode" MaximumValue="999999" MinimumValue="100001"
                        Type="Integer"></asp:RangeValidator>--%>
                    <asp:RequiredFieldValidator ID="Requiredfieldvalidator5" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtpincode" ErrorMessage="Please enter Pincode" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Telephone No. <font color="red"><b></b></font>
                    </span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txttelephone" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Mobile No. </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmobileno" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                    <!--asp:requiredfieldvalidator id="Requiredfieldvalidator7"  ControlToValidate="txtmobileno" ErrorMessage="Please enter Mobile Number code"	Display="Dynamic">*</asp:requiredfieldvalidator></td-->
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <asp:Label ID="lblstatusdate" runat="server" CssClass="normalTextSmallerBold" Text="Taken Over Date"></asp:Label><span
                        class="normalTextSmallerBold"><font color="red"><b>*</b></font></span>
                </td>
                <td valign="top"  style="position: relative;">
                    <asp:TextBox ID="txtstatusdate" runat="server" CssClass="fr2 datepicker" MaxLength="50"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator26" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                        ErrorMessage="Please enter date" ControlToValidate="txtstatusdate"></asp:RequiredFieldValidator><asp:RegularExpressionValidator
                            ID="revsdate" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter proper start date Ex. 01/02/2005"
                            ControlToValidate="txtstatusdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"></asp:RegularExpressionValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Remarks</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="250" Rows="4"
                        Width="320" TextMode="multiline"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Customer Branch</span> <font color="red"><b><span runat="server" id="spancustomerstar">*</span></b></font>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtCustomerBranch" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                    <asp:RequiredFieldValidator
                        ID="rfvcustomerBranch" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="txtCustomerBranch" ErrorMessage="Please enter Customer Branch" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblCashLimit" runat="server">Cash Limit <font color="red"><b>*</b></font></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtCashLimit" runat="server" CssClass="fr2" MaxLength="9" Enabled="True"></asp:TextBox><asp:RequiredFieldValidator
                        ID="Requiredfieldvalidator3" runat="server" CssClass="normalTextSmaller" ControlToValidate="txtCashLimit"
                        ErrorMessage="Please enter Cash Limit" Display="Dynamic"></asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblmodifiedon" runat="server">Modified On </asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" MaxLength="40" Enabled="False"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label1" runat="server">Additional Info 1</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtaddnInfo1" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label2" runat="server">Additional Info 2</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtaddnInfo2" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label3" runat="server">Additional Info 3</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtaddnInfo3" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label4" runat="server">Additional Info 4</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtaddnInfo4" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label5" runat="server">Additional Info 5</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtaddnInfo5" runat="server" CssClass="fr2" MaxLength="20"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lbldepdivisioncode" runat="server">Dep Division Code</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtdepdivisioncode" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblPickupLocCode" runat="server">Pickup Location Code</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtPickupLocationCode" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblEnrichmentCode1" runat="server">Enrichment Code1</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtEnrichmentCode1" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblEnrichmentCode2" runat="server">Enrichment Code2</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" >
                    <asp:TextBox ID="txtEnrichmentCode2" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblEnrichmentCode3" runat="server">Enrichment Code3</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:TextBox ID="txtEnrichmentCode3" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Merge <font color="red"><b></b></font></span>
                </td>
                <td valign="top" >
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Yes" ID="rdbMergeYes"
                        runat="server" GroupName="merge"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="No" ID="rdbMergeNo"
                        runat="server" GroupName="merge"></asp:RadioButton>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">City Limit <font color="red"><b></b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="WithIn"
                        ID="rdbwithin" runat="server" Checked="true" GroupName="citylimit"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Beyond"
                        ID="rdbbeyond" runat="server" GroupName="citylimit"></asp:RadioButton>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">QR Code Enable<font color="red"><b></b></font></span>
                </td>
                <td valign="top" >
                    <asp:RadioButton CssClass="normalTextSmallerBold" AutoPostBack="true" RepeatColumns="4" Text="Yes"
                        ID="rdbyes" runat="server" GroupName="qrcodeenable"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" AutoPostBack="true" RepeatColumns="4" Text="No"
                        ID="rdbno" runat="server" GroupName="qrcodeenable"></asp:RadioButton>
                    <asp:CustomValidator ID="CustomValidator1" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select Qr Code Enable" ClientValidationFunction="CustomValidator1_ClientValidate"></asp:CustomValidator>
                </td>
            </tr>
            <tr runat="server" id="rowQRCodeType" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">QR Code Type<font color="red"><b></b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Static"
                        ID="rdoStaticQRCode" runat="server" Checked="false" GroupName="qrcodeType"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Dynamic"
                        ID="rdoDynamicQRCode" runat="server" GroupName="qrcodeType"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="NA"
                        ID="rdoNAQRCode" runat="server" GroupName="qrcodeType"></asp:RadioButton>
                    <asp:CustomValidator ID="CustomValidator4" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select Qr Code Type" ClientValidationFunction="CustomValidator4_ClientValidate"></asp:CustomValidator>
                </td>
            </tr>

            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Client Arrangement <font color="red"><b></b></font>
                    </span>
                </td>
                <td valign="top">
                    <span class="normalTextSmallerBold">Clear +<font color="red"><b></b></font></span>
                    <asp:TextBox ID="txtarrangement" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredfieldvalidatorArrangement" runat="server"
                        CssClass="normalTextSmaller" ControlToValidate="txtarrangement" ErrorMessage="Please enter Client Arrangement "
                        Display="Dynamic" Enabled="false">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Level <font color="red"><b></b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlPlevel" runat="server" Width="100px">
                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                        <asp:ListItem Value="9" Text="9"></asp:ListItem>
                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label6" runat="server">Deposit Bank</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:TextBox ID="txtdepositbank" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Frequency Type <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlfrequencyType" runat="server" Width="100px" AutoPostBack="true">
                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Daily"></asp:ListItem>
                        <asp:ListItem Value="2" Text="Weekly"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr id="daynorow" runat="server">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label7" runat="server">Days</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label9" runat="server" Width="100">Mon</asp:Label></span> <span class="normalTextSmallerbold">
                            <asp:Label ID="Label10" runat="server" Width="100">Thue</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label11" runat="server" Width="100">Wed</asp:Label></span> <span class="normalTextSmallerbold">
                            <asp:Label ID="Label12" runat="server" Width="100">Thur</asp:Label></span>
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label13" runat="server" Width="100">Fri</asp:Label></span> <span class="normalTextSmallerbold">
                            <asp:Label ID="Label14" runat="server" Width="100">Sat</asp:Label></span>
                </td>
            </tr>
            <tr id="routerow" runat="server">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label8" runat="server">Route</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:DropDownList ID="ddlmon" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    <%--<asp:RangeValidator ID="RangeValidator15" runat="server" CssClass="normalTextSmaller"
                            Display="Dynamic" ErrorMessage="Please select Mon" ControlToValidate="ddlmon"
                            Type="Integer" MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>--%>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddltue" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlwed" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlthur" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlfri" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlsat" runat="server" CssClass="fr2" DataTextField="routeno"
                        DataValueField="routeid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;&nbsp;&nbsp; <span class="normalTextSmallerbold">
                        <asp:DropDownList ID="ddlroute1" runat="server" CssClass="fr2" DataTextField="routeno"
                            DataValueField="routeid">
                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                        </asp:DropDownList>
                    </span><span class="normalTextSmallerbold">&nbsp;&nbsp;<asp:Button ID="btnapplyroute"
                        runat="server" Text="Apply Route" CausesValidation="false" />
                    </span>
                </td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">STOP LOI <font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:FileUpload ID="fuUploadSLA" runat="server" />
                    <span style="font-size: 12px"><font color="red"><b>Note:-</b> Select only.PNG,.PDF,.WORD,.MSG
                        and .XLSX files. </font></span>
                </td>
                <td></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">MHA / NON MHA<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton CssClass="normalTextSmallerBold" AutoPostBack="false" RepeatColumns="4" Text="MHA"
                        ID="rdoMHA" runat="server" GroupName="MHA"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" AutoPostBack="false" RepeatColumns="4" Text="NON MHA"
                        ID="rdoNONMHA" runat="server" GroupName="MHA"></asp:RadioButton>
                    <asp:RadioButton CssClass="normalTextSmallerBold" AutoPostBack="false" RepeatColumns="4" Text="NA"
                        ID="rdoMHA_NA" runat="server" GroupName="MHA"></asp:RadioButton>
                    <asp:CustomValidator ID="CustomValidator6" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select MHA/NON MHA" ClientValidationFunction="CustomValidator5_ClientValidate"></asp:CustomValidator>
                </td>
                <td></td>
            </tr>

            
         <tr runat="server" id="Loosecashbtn">
             <td valign="top" align="left" width="25%">
                 <span class="normalTextSmallerBold">Is Loose Cash <font color="red"><b>*</b></font></span>
             </td>
             <td valign="top">
                 <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="Yes" ID="Rbloosecashyes"
                     runat="server" GroupName="Loosecash"></asp:RadioButton>
                 <asp:RadioButton CssClass="normalTextSmallerBold" RepeatColumns="4" Text="No" ID="RbloosecashNo"
                     runat="server" GroupName="Loosecash"></asp:RadioButton>
                 <asp:CustomValidator ID="custLooseCashValidator" Visible="false" Enabled="false" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select Loose Cash" ClientValidationFunction="CustomValidator6_ClientValidate"></asp:CustomValidator>
             </td>
         </tr>

              <tr runat="server" id="lblshopid">
                    <td valign="top" align="left" width="25%" >
                        <span class="normalTextSmallerBold">Shop ID <font color="red"><b>*</b></font></span>
                   </td>

                   <td valign="top">
                      <asp:TextBox ID="textboxshopid" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                         <asp:CustomValidator ID="rfvShopId" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please enter Shop ID" ClientValidationFunction="CustomValidator47_ClientValidate" OnServerValidate="rfvShopId_ServerValidate"></asp:CustomValidator>
          
                  </td>
                   
             
               </tr>

           

            <%--Added on 21-sep-2021--%>
            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr runat="server" id="billingrule1" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerBold">Billing Rule<font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">

                    <span class="normalTextSmallerBold">
                        <asp:Label ID="Label18" runat="server" Width="300">Charge Type<font color="red"><b>*</b></font></asp:Label></span>


                    <span class="normalTextSmallerBold">
                        <asp:Label ID="Label19" runat="server" Width="300">Rule<font color="red"><b>*</b></font></asp:Label></span>
                </td>
            </tr>
            <tr runat="server" id="billingrule2" visible="false">
                <td valign="top" align="left" width="25%">&nbsp;
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlBillingChargeType" runat="server" CssClass="dropdownRule" AutoPostBack="true" OnSelectedIndexChanged="ddlBillingChargeTypeIndexChanged"
                        DataValueField="chargetype" DataTextField="chargetype">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                    </asp:DropDownList>&nbsp;
                    <asp:DropDownList ID="ddlBillingRule" runat="server" CssClass="fr2 dropdownRule" DataTextField="RuleName"
                        DataValueField="ID">
                        <asp:ListItem Value="0">Select</asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;
                    <input id="btnAddRule" type="button" value="Add Rule" disabled="disabled" name="btnAddRule" runat="server" />
                    &nbsp;
                    <%--<input id="trigger" class="viewRule" type="button" value="View Rule" name="btnViewRule" runat="server" />--%>
                </td>
                <td valign="top" bgcolor="#eeeeee"></td>
            </tr>
            <tr runat="server" id="billingrule3" visible="false">
                <td></td>
                <td>
                    <asp:HiddenField ID="hdnRuleID" runat="server" Value="" />
                    <asp:GridView ID="GridView1" runat="server" CssClass="table-bordered" Style="width: 100%; font-size: .95em;" OnRowDeleting="GridView1_RowDeleting" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="ID" HeaderText="RuleID" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="ruletype" HeaderText="Rule Type" ItemStyle-Width="50px" />
                            <asp:BoundField DataField="Charge_Type" HeaderText="Charge Type" ItemStyle-Width="150px" />
                            <asp:BoundField DataField="Rule_Name" HeaderText="Rule Name" ItemStyle-Width="250px" />
                            <asp:BoundField DataField="Added_On" HeaderText="Added On" ItemStyle-Width="150px" />
                            <asp:BoundField DataField="Added_By" HeaderText="Added By" ItemStyle-Width="100px" />
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <asp:Button Text="Delete" runat="server" Enabled="false" CommandName="Delete" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField>
                                <ItemTemplate>
                                    <input id="btnGetTime" type="button" value="View" onclick="ShowBillingRule(<%# Eval("ID") %>)" />
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </td>
            </tr>

            <tr>
                <td>&nbsp;</td>
            </tr>
            <tr>
                <td>
                    <div id="overlay">
                        <div id="popup">
                            <div class="ui-dialog-titlebar ui-widget-header ui-corner-all ui-helper-clearfix">
                                <span id="ui-id-1" class="ui-dialog-title">Rule Summary</span>
                                <a href="#" class="ui-dialog-titlebar-close ui-corner-all" id="close">X</a>
                            </div>
                            <div id="strBuild">
                            </div>
                        </div>
                    </div>
                </td>
            </tr>


            <%--Added on 17-10-2018  Mrunmay--%>

            <tr runat="server" id="trSafeNo" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label15" runat="server">Safe Number</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span>
                </td>
                <td valign="top">
                    <asp:DropDownList runat="server" ID="ddlSafeID" Width="250px" DataValueField="safeid"
                        DataTextField="safeno">
                    </asp:DropDownList>
                    <asp:RangeValidator ID="refddlSafeNo" MinimumValue="1" MaximumValue="9999999"
                        runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please select Safe No"
                        ControlToValidate="ddlSafeID"></asp:RangeValidator>
                </td>
            </tr>
            <tr runat="server" id="trOTP" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label16" runat="server">is OTP SMS Mandatory</asp:Label><font color="red"><b>*</b></font></span>
                </td>
                <td valign="top">
                    <asp:RadioButton ID="rdoOTPYes" CssClass="normalTextSmallerBold" runat="server" Text="Yes" GroupName="OTP" />
                    <asp:RadioButton ID="rdoOTPNo" CssClass="normalTextSmallerBold" runat="server" Text="No" GroupName="OTP" />
                    <asp:RadioButton ID="rdoOTPNA" CssClass="normalTextSmallerBold" runat="server" Text="NA" GroupName="OTP" />
                    <asp:CustomValidator ID="CustomValidator2" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select OTP SMS Mandatory" ClientValidationFunction="CustomValidator2_ClientValidate"></asp:CustomValidator>
                </td>
            </tr>
            <tr runat="server" id="trCountingVerification" visible="false">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="Label17" runat="server">is Counting Verification Mandatory</asp:Label><font color="red"><b>*</b></font></span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton ID="rdoCVYes" CssClass="normalTextSmallerBold" runat="server" Text="Yes" GroupName="CV" />
                    <asp:RadioButton ID="rdoCVNo" CssClass="normalTextSmallerBold" runat="server" Text="No" GroupName="CV" />
                    <asp:CustomValidator ID="CustomValidator3" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select Counting Verification Mandatory" ClientValidationFunction="CustomValidator3_ClientValidate"></asp:CustomValidator>
                </td>

                
            </tr>
            <tr runat="server" id="trMBCRole">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblMBCRole" runat="server">MBC Role</asp:Label><font color="red"><b>*</b></font>
                    </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:DropDownList ID="ddlMBCRole" runat="server" CssClass="fr2" DataTextField="role"
                        DataValueField="roleid">
                        <asp:ListItem Value="0">--Select--</asp:ListItem>
                    </asp:DropDownList>

                    <asp:RangeValidator ID="rvMBCRole" runat="server" CssClass="normalTextSmaller"
                        ControlToValidate="ddlMBCRole" ErrorMessage="Please select MBC Role" Display="Dynamic"
                        MaximumValue="999999" MinimumValue="1" Type="Integer"></asp:RangeValidator>
                </td>
            </tr>
            <tr runat="server" id="trMBCBundelCount">
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold">
                        <asp:Label ID="lblMBCBundelCount" runat="server">MBC Bundel Count Entry Required</asp:Label><font color="red"><b>*</b></font>
                    </span>
                </td>
                <td valign="top" bgcolor="#eeeeee">
                    <asp:RadioButton ID="rboMBCBundelYES" CssClass="normalTextSmallerBold" runat="server" Text="Yes" GroupName="MBCBundel" />
                    <asp:RadioButton ID="rboMBCBundelNO" CssClass="normalTextSmallerBold" runat="server" Text="No" GroupName="MBCBundel" />
                    <asp:CustomValidator ID="CustomValidator5" CssClass="normaltextsmaller" runat="server" Display="Dynamic" ErrorMessage="Please Select MBC Budel Count" ClientValidationFunction="CustomValidator4_ClientValidate"></asp:CustomValidator>
                </td>
            </tr>


            <tr>
                <td valign="top" align="left" width="25%">
                    <span class="normalTextSmallerbold"></span>
                </td>
                <td>
                    <asp:Label ID="lblRMsg" runat="server" Font-Size="XX-Small" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" DisplayMode="BulletList" HeaderText="We have found following Errors"
                        ShowSummary="True"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Text="Please select Vendor Name"
                            Visible="False"></asp:Label></font>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <font color="red">
                        <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Text="Please select Product Name"
                            Visible="False"></asp:Label></font>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="2" cellpadding="3" width="100%" border="0">
                        <tr>
                            <td width="25%"></td>
                            <td valign="top" align="left" width="75%">
                                <input id="lbsubmit" accesskey="s" type="submit" value="Submit" name="lbsubmit" runat="server" />
                                <asp:Button ID="btnapprove" runat="server" Text="Submit&Approve" />
                                <input id="lbSave" accesskey="e" type="submit" value="Submit &amp; Exit" name="lbSave"
                                    runat="server" />
                                <input id="btnclose" accesskey="c" type="button" value="Exit" runat="server" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblstopnamemsg" Font-Bold="true" ForeColor="red" runat="server" EnableViewState="False"></asp:Label>
                </td>
            </tr>
            <tr>
                <td class="normalTextSmaller" align="center" colspan="2">
                    <asp:Label ID="lblBillingRule" Font-Bold="true" Font-Size="Small" ForeColor="red" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2" height="215">
                    <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
                </td>
            </tr>
            <tr>
                <asp:HiddenField ID="hdndata" runat="server" />
            </tr>
        </tbody>
    </table>
    <style type="text/css">
        .ui-datepicker {
            top: 904px !important;
        }

        div.ui-datepicker {
            font-size: 9px !important;
        }

        .ui-datepicker TD {
            font-size: 9px !important;
        }
    </style>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            $.ajax({
                type: "POST",
                url: "editstops.aspx/doSomething",
                data: "{'id':'1'}",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (data) {
                    var returnedstring = data.d;
                    var jsondata = $.parseJSON(data.d);
                }
            });
        });
        $(document).ready(function () {
            $(".viewRule").click(function () {
                $('#overlay').fadeIn(300);
            });
            $('#close').click(function () {
                $('#overlay').fadeOut(300);
            });
        });

    </script>--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".viewRule").click(function () {
                $('#overlay').fadeIn(300);
            });
            $('#close').click(function () {
                $('#overlay').fadeOut(300);
            });
        });
        function ShowBillingRule(ID) {
            $.ajax({
                type: "POST",
                url: "editstops.aspx/GetBillingRule",
                data: '{ruleID: "' + ID + '" }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: OnSuccess,
                failure: function (response) {
                    alert(response.d);
                }
            });
        }
        function OnSuccess(response) {
            //alert(response.d);   ruleids
            $("#strBuild").html(response.d);
            $('#overlay').fadeIn(300);
        }
    </script>
</asp:Content>


<%--D:\Projects\Files
    Stop
kiosk
burial
--%>