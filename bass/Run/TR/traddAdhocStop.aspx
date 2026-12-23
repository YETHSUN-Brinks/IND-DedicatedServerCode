<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.traddAdhocStop" CodeFile="traddAdhocStop.aspx.vb"
    MaintainScrollPositionOnPostback="true" %>

<link href="../../Css/Styles.css" rel="stylesheet" type="text/css" />

<head id="Head1" runat="server">
    <title>Add Adhoc Stop in Route</title>
    <style type="text/css">
        .style2  
        {  
            width: 56px;  
            height: 26px;  
            position: absolute;  
            left: 36px;  
            top: 127px;  
        }  
        .style3  
        {  
            width: 128px;  
            height: 22px;  
            position: absolute;  
            left: 11px;  
            top: 79px;  
        }  
        .style4  
        {  
            width: 128px;  
            height: 22px;  
            position: absolute;  
            left: 10px;  
            top: 46px;  
        } 

        div {
              line-height: 20px;
            }
#data {
    width: 100px;
    overflow: hidden;
    white-space: nowrap;
    text-overflow: ellipsis;
    font-size: 0.6em;
    font-weight: normal;    
}

#disp {
    font-size: 0.6em;
    font-weight: normal;    
}

#data:hover{
    overflow: visible; 
    white-space: normal; 
    width: 50px;
    position: absolute;
    background-color:#FFF;
}
#data:hover+div {
    margin-top:20px;
}

    </style>
      
    <!-- #Include virtual="../../js/global.js" -->
</head>

<body id="Body1" topmargin="0" leftmargin="0" runat="server">
    <form id="form1" runat="server">
        <table cellspacing="0" cellpadding="0" width="100%" bgcolor="#ffffff" border="0">
            <tr>
                <td width="100%" colspan="2" align="left" valign="middle" background="../../images/top1bg.gif"
                    height="58">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td width="10%" valign="top">
                                <asp:Image runat="server" ID="imglogo" ImageUrl="../../Images/logo.gif" />
                            </td>
                            <td width="100%">
                                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                    <tr>
                                        <td width="100%" align="center">
                                            <asp:Label ID="lblprjname" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tr>
                                                    <td width="70%">&nbsp;
                                                    </td>
                                                    <td>
                                                        <a href="#" runat="server" id="athelp" title="Help">Help</a>
                                                    </td>
                                                    <td>
                                                        <a href="#" title="Contact" runat="server" id="atcontact">Contact</a>
                                                    </td>
                                                    <td>
                                                        <a href="~/logout.aspx" title="Sign out" runat="server" id="atso">Sign Out</a>
                                                    </td>
                                                    <td class="li">
                                                        <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                        </b>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2" height="19px" bgcolor="#8caee1" valign="top">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tr>
                            <td colspan="2" align="left" valign="top">
                                <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                    size="2">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;
                                <img alt="" hspace="0" src="../../Images/arrow1.gif" border="0" /><font face="arial"
                                    size="2">&nbsp;<a runat="server" id="aBanner" title="Home">Add Adhoc Stop in DailyRun</a></font>
                            </td>
                            <td>

                                <%--<BA:approveatm ID="Approveatm1"  Visible ="true" runat="server"/>--%>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2" height="1" bgcolor="#0066cc">
                    <%-- <img src="../images/0x0.gif" border="0" height="1">--%>
                </td>
            </tr>
            <tr>
                <td bgcolor="#ffffff" width="80%" valign="top">
                    <table cellpadding="0" cellspacing="0" border="0" width="100%">
                        <tr>
                            <td align="center"></td>
                        </tr>
                    </table>
                </td>
            </tr>



        </table>

        <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
            <tr>
                <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                    <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
            </tr>
            <tr>
                <td valign="top" width="100%">
                    <table cellspacing="2" cellpadding="1" width="100%" border="0">
                        <tr>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold">BRANCH </span>
                            </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold">Run No </span>
                                </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold">Run Date </span>
                                </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold">ATMO1 </span>
                                </td>
                            <td width="40%"></td>
                        </tr>
                        <tr>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                    ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                
                            </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:Label ID="lblmrno" runat="server" CssClass="normalTextSmallerBold"></asp:Label><asp:Label
                                    ID="lblrouteid" runat="server" CssClass="normalTextSmallerBold" Visible="False"></asp:Label>
                                <asp:HiddenField ID="hdnatmofficer1empid" runat="server" />
                                <asp:HiddenField ID="hdnatmofficer2empid" runat="server" />
                                <asp:HiddenField ID="hdniscompleted" runat="server" />
                                <asp:HiddenField ID="hdnsubstoptype" runat="server" />

                            </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td valign="top" align="left" width="15%">
                                <span class="normalTextSmallerBold"></span>
                                <asp:Label ID="lblatmo1" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            </td>
                            <td width="40%"></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td bgcolor="#0066cc" colspan="2" height="1">
                    <img height="1" src="../../images/0x0.gif" border="0"></td>
            </tr>
            <tr>
                <td>
                    <table cellspacing="2" cellpadding="0" width="100%" border="0">
                        <tr>
                            <td class="smlheading" valign="top" width="15%">Billing Customer <font color="red"><b>*</b></font></td>
                            <td class="smlheading" valign="top" width="15%">Stop Type</td>
                            <td class="smlheading" valign="top" width="15%">Stop ID <font color="red"><b>*</b></font></td>
                            <td class="smlheading" valign="top" width="15%">Service Type <font color="red"><b>*</b></font></td>
                            <td class="smlheading" valign="top" width="40%">City Limit <span id="spanCitylimitStar" runat="server"><font color="red"><b>*</b></font></span></td>

                        </tr>
                        <tr>
                            <td valign="top" width="15%">
                                <asp:DropDownList ID="ddlbillingcustomer" AutoPostBack="true" runat="server" CssClass="fr4" DataValueField="billtocustomerid"
                                    DataTextField="billtocustomer">
                                </asp:DropDownList>
                                <asp:RangeValidator
                                    ID="rangeBilltocustomer" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select Billing Customer" ControlToValidate="ddlbillingcustomer" Type="Integer"
                                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                            </td>
                            <td valign="top" width="15%">
                                <asp:DropDownList ID="ddlsubstoptype" runat="server" AutoPostBack="true" CssClass="fr4" DataValueField="substoptypeid"
                                    DataTextField="substoptype">
                                </asp:DropDownList>
                            </td>
                            <td valign="top" width="15%">
                                <asp:DropDownList ID="ddlstopid" runat="server" AutoPostBack="true" CssClass="fr4" DataValueField="stopid"
                                    DataTextField="stopname">
                                </asp:DropDownList><asp:RangeValidator
                                    ID="rangeStopId" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select Stop ID" ControlToValidate="ddlstopid" Type="Integer"
                                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator></td>
                            <td valign="top" width="15%">
                                <asp:DropDownList ID="ddlservicetype" runat="server" AutoPostBack="true" CssClass="fr4">
                                    <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Pickup" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Delivery" Value="2"></asp:ListItem>
                                </asp:DropDownList><asp:RangeValidator
                                    ID="rangeServiceType" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select Service Type" ControlToValidate="ddlservicetype" Type="Integer"
                                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                            </td>
                            <td valign="top" width="40%">
                                <asp:DropDownList ID="ddlcitylimit" runat="server" AutoPostBack="true" CssClass="fr4">
                                    <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Inter City" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Intra City" Value="2"></asp:ListItem>
                                </asp:DropDownList><asp:RangeValidator
                                    ID="rangeCityLimit" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select City Limit" ControlToValidate="ddlcitylimit" Type="Integer"
                                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                            </td>


                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td bgcolor="#0066cc" colspan="2" height="1">
                    <img height="1" src="../../images/0x0.gif" border="0"></td>
            </tr>
            <tr>
                <td valign="top" align="left" width="100%" bgcolor="#ffffff" colspan="2">
                    <table width="100%" border="0" cellpadding="1" cellspacing="1">
                        <tr>
                            <td class="smlheading" valign="top" width="18%"><span>Commodity <font color="red"><b>*</b></font>
                            </span></td>
                            <td class="smlheading" valign="top" width="18%">
                                <asp:DropDownList ID="ddlcommodity" runat="server" CssClass="fr4">
                                    <asp:ListItem Text="--Select--" Value="-1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Cash" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Chq/DD/Doc" Value="19"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:HiddenField ID="hdnAddEditFlag" runat="server" Value="Add" />
                                <asp:HiddenField ID="hdndailyrunstopid" runat="server" />
                                <asp:RangeValidator
                                    ID="rangeCommodity" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please select Commodity" ControlToValidate="ddlcommodity" Type="Integer"
                                    MinimumValue="1" MaximumValue="9999999" EnableClientScript="True"></asp:RangeValidator>
                            </td>
                            <td width="2%"></td>
                            <td class="smlheading" valign="top" width="10%"><span>Amount <font color="red"><b>*</b></font>
                            </span></td>
                            <td class="smlheading" valign="top" width="52%">
                                <asp:TextBox runat="server" CssClass="fr2" ID="txtamount" MaxLength="25"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvAmount" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Amount" ControlToValidate="txtamount"></asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="rangeAmount" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter only numeric" ControlToValidate="txtamount"
                                    Type="Integer" MinimumValue="1" MaximumValue="999999999" EnableClientScript="True"></asp:RangeValidator>
                            </td>
                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="18%"><span>Customer Name <font color="red"><b>*</b></font>
                            </span></td>
                            <td class="smlheading" valign="top" width="18%" bgcolor="#eeeeee">
                                <asp:TextBox runat="server" CssClass="fr2" Width="200" ID="txtcustomername" MaxLength="100"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvCustomerName" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Customer Name" ControlToValidate="txtcustomername"></asp:RequiredFieldValidator>
                            </td>
                            <td width="2%"></td>
                            <td class="smlheading" valign="top" width="10%"><span>Sr. Number 
                            </span><span id="spanSrNumberStar" runat="server"><font color="red"><b>*</b></font></span></td>
                            <td class="smlheading" valign="top" width="52%">
                                <asp:TextBox runat="server" CssClass="fr2" ID="txtsrnumber" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvSrNumber" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Sr. Number" ControlToValidate="txtsrnumber"></asp:RequiredFieldValidator>
                            </td>


                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="18%"><span id="spanPickupAddres" runat="server">Pickup Address </span>
                                <span><font color="red"><b>*</b></font></span>
                            </td>
                            <td class="smlheading" valign="top" width="18%">
                                <asp:TextBox runat="server" CssClass="fr2" MaxLength="500" TextMode="MultiLine" Width="240" ID="txtpickupaddress" ></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvPickupAddress" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Pickup Address" ControlToValidate="txtpickupaddress"></asp:RequiredFieldValidator>
                            </td>
                            <td width="2%"></td>
                            <td class="smlheading" valign="top" width="10%"><span>CRN No. </span><span id="spanCRNNoStar" runat="server"><font color="red"><b>*</b></font></span></td>
                            <td class="smlheading" valign="top" width="52%" bgcolor="#eeeeee">
                                <asp:TextBox runat="server" CssClass="fr2" ID="txtcrnno" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvCRNNumber" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter CRN Number" ControlToValidate="txtcrnno"></asp:RequiredFieldValidator>

                            </td>


                        </tr>
                        <tr>
                            <td class="smlheading" valign="top" width="18%"><span id="spanDepositAddress" runat="server" >Deposit Address </span>
                                <span><font color="red"><b>*</b></font></span>
                            </td>
                            <td class="smlheading" valign="top" width="18%" bgcolor="#eeeeee">
                                <asp:TextBox runat="server" CssClass="fr2" Width="240" MaxLength="500" TextMode="MultiLine" ID="txtdepositaddress"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvDepositAddress" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Deposit Address" ControlToValidate="txtdepositaddress"></asp:RequiredFieldValidator>
                            </td>
                            <td width="2%"></td>
                            <td class="smlheading" valign="top" width="10%"><span>Acc. No. </span><span id="spanAccountNoStar" runat="server"><font color="red"><b>*</b></font></span></td>
                            <td class="smlheading" valign="top" width="52%">
                                <asp:TextBox runat="server" CssClass="fr2" ID="txtaccountno" MaxLength="50"></asp:TextBox>
                                <asp:RequiredFieldValidator
                                    ID="rfvAccountNo" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                    ErrorMessage="Please enter Acc. No." ControlToValidate="txtaccountno"></asp:RequiredFieldValidator>
                            </td>

                        </tr>
                        <tr>
                            <td width="100%" colspan="5">
                                <table width="100%" border="0">
                                    <tr>
                                        <td width="52%" align="right">
                                            <asp:Button ID="btnaddnew" Text="Add New" CausesValidation="false" Visible="false" runat="server" ></asp:Button>
                                            <asp:Button ID="btnsubmit" Text="Submit" runat="server" AccessKey="S"></asp:Button></td>
                                        <td width="48%">
                                            <input id="Button1" causesvalidation="false"  type="button" value="Cancel"
                                                name="lbsubmit" runat="server" accesskey="C"></td>
                                    </tr>
                                    <tr>
                                        <td width="100%" colspan="2" align="right">
                                            <table width="100%" border="0">
                                                <tr>
                                                    <td width="57%" align="right">
                                                        <asp:Label runat="server" ID="lblValidationMessage"  CssClass="normaltextsmaller"> </asp:Label>
                                                    </td>
                                                    <td width="43%"></td>
                                                </tr>
                                            </table>

                                        </td>
                                        <td width="48%" align="left"></td>
                                    </tr>
                                </table>
                            </td>

                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">

                    <asp:ValidationSummary ID="vsholdcode" runat="server" CssClass="normalTextSmaller"
                        EnableClientScript="True" ShowSummary="True" HeaderText="We have found following Errors"
                        DisplayMode="BulletList"></asp:ValidationSummary>
                </td>
            </tr>
            <tr>
                <td width="100%" colspan="2">
                    <table cellspacing="1" cellpadding="1" width="100%">
                        <tr>
                            <td width="35%">&nbsp;</td>
                            <td valign="top" align="right" width="10%"></td>
                            <td valign="top" align="right" width="10%"></td>
                            <td width="45%"></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td valign="top" colspan="2">
                    <table width="100%" cellpadding="1" cellspacing="1" border="0">
                        <tr>
                            <td width="50%">
                                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+T ;</b></span>&nbsp;<span
                        class="normalTextsmaller">Cancel : <b>ALT+C</b></span>&nbsp;<span class="normalTextsmaller">Search
                        : <b>ALT+S</b></span>
                            </td>
                            <td width="50%" align="right" >
                            <span class="normalTextSmaller">D : Completed, S : Scheduled, C : Cancelled</span>
                                </td>

                        </tr>
                    </table>
                    
                </td>
                
            </tr>
        </table>
        <table width="100%" >
            <tr>
                <td width="100%">
                    <asp:DataGrid ID="dgdrstop" runat="server" AllowPaging="False" BorderColor="#ffffff"
                    BorderWidth="0 px" AllowSorting="True" DataKeyField="dailyrunstopid" Font-Names="verdana"
                    CellSpacing="0" CellPadding="2" BorderStyle="None" AutoGenerateColumns="False"
                    ShowFooter="true" EnableViewState="True" HeaderStyle-BackColor="#eeeeee" Width="100%"
                    AlternatingItemStyle-BackColor="#eeeeee">
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="2%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:ImageButton ID="ibEdit" runat="server" CommandName="select" CausesValidation="false" ImageUrl="../../images/icon-pencil.gif" />                                
                                <asp:HiddenField ID="hdnstopid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.stopid")%>' />
                                <asp:HiddenField ID="hdncomodityid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.comodityid")%>' />
                                <asp:HiddenField ID="hdnbilltocustomerid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.billtocustomerid")%>' />
                                <asp:HiddenField ID="hdnsubstoptypeid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.substoptypeid")%>' />
                                <asp:HiddenField ID="hdnsubstoptype_grid" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.substoptype")%>' />
                                <asp:HiddenField ID="hdnisEditIconVisible" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.isEditIconVisible")%>' />
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbbilltocustomer" runat="server" Text="Billing Customer"  
                                    ></asp:LinkButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="data"><%#DataBinder.Eval(Container, "DataItem.billtocustomer")%></div>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbstopname" runat="server" Text="Stop ID"  CommandArgument="stopname"
                                    CommandName="stopname"></asp:LinkButton>
                                <asp:ImageButton ID="stopname" runat="server" AlternateText="Sort" ImageUrl="../../images/up.gif"
                                    Visible="false" CommandArgument="stopname" CausesValidation="False" CommandName="stopname"
                                    ></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.stopname")%></div>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Stop Type"  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.substoptype")%></div>
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="4%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Comm."  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.comodity")%></div>
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="4%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Service"  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.adhoc_activityType")%></div>
                                <asp:HiddenField ID="hdnadhocactivitytype" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_activityType")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Customer Name"  ></asp:LinkButton>
                             
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="data"><%#DataBinder.Eval(Container, "DataItem.adhoc_customername")%></div>
                                <asp:HiddenField ID="hdnadhoc_customername" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_customername")%>' />   
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Pickup Address" ></asp:LinkButton>
                               
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="data"><%#DataBinder.Eval(Container, "DataItem.pickupaddress")%></div>
                                <asp:HiddenField ID="hdnpickupaddress" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.pickupaddress")%>' />   
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Deposit Address"  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="data"><%#DataBinder.Eval(Container, "DataItem.adhoc_deposit_delivery_Address")%></div>
                                <asp:HiddenField ID="hdndepositaddress" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_deposit_delivery_Address")%>' />       
                            </ItemTemplate>
                        </asp:TemplateColumn>
                              <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="City Limit"  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.adhoc_citylimit")%></div>
                                <asp:HiddenField ID="hdncitylimit" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_citylimit")%>' />       
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Amount"  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.parcelvalue")%></div>
                                <asp:HiddenField ID="hdnamount" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.parcelvalue")%>' />       
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="SR.No."  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.adhoc_requestno")%></div>
                                <asp:HiddenField ID="hdnsrno" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_requestno")%>' />       
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="CRN No."  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.adhoc_crnno")%></div>
                                <asp:HiddenField ID="hdncrnno" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_crnno")%>' />       
                                
                            </ItemTemplate>
                        </asp:TemplateColumn>
                       <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton runat="server" Text="Acc. No."  ></asp:LinkButton>
                                
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.adhoc_accountno")%></div>
                                <asp:HiddenField ID="hdnaccno" runat="server" Value='<%#DataBinder.Eval(Container, "DataItem.adhoc_accountno")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                         <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Left" Width="1%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left"  VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <ItemTemplate>
                                <div id="disp"><%#DataBinder.Eval(Container, "DataItem.dataentrystatus")%></div>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                    </Columns>
                </asp:DataGrid>
                </td>
            </tr>
        </table>
    </form>
</body>
