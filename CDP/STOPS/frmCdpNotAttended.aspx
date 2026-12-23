<%@ Page Title="" Language="VB" MasterPageFile="~/MPBASSMain.master" AutoEventWireup="false"  CodeFile="frmCdpNotAttended.aspx.vb" Inherits="BASS.STOPS_frmCdpNotAttended" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="approveatm" Src="~/UserControls/approvalstatus.ascx" %>
<%@ Register TagPrefix="BA" TagName="date" Src="~/UserControls/datecontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="dateCalenderControl" Src="~/UserControls/dateCalendercontrol.ascx" %>
<%@ Register TagPrefix="BA" TagName="AccessType" Src="~/UserControls/AccessType.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="CPH1" runat="Server">
    <%-- <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a href="../../../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-Masters
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Stops&nbsp;
     <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;CDP Not Attended Entry</font>--%>

    <script language="javascript" type="text/javascript">  

        function onSelectedIndexChanged() {
            if (document.getElementById("<%=ddlReason.ClientID%>").value == "--Select --")
                 {

                alert("Please select reason")
                return false;
            }
           
          else if (Validate() == true) {
                return true;
            }
            

            else {
                return true;
            }

        }
       
        function Validate() {

            var gv = document.getElementById("<%=DgNotAttended.ClientID%>");
            var rbs = gv.getElementsByTagName("input");
            var flag = 0;
            for (var i = 0; i < rbs.length; i++) {
                if (rbs[i].type == "checkbox") {
                    if (rbs[i].checked) {
                        flag = 1;
                        break;
                    }
                }
            }
            if (flag == 0) {
                alert("Select atleast one Stop.");
                return false;
            }
            else {
                return true;
            }
        }

        function SelectAll(chkallheader) {

            if (chkallheader.checked == true) {
                var i;
                for (i = 0; i < document.forms[0].elements.length; i++) {
                    if ((document.forms[0].elements[i].type == 'checkbox') &&
                    (document.forms[0].elements[i].name.indexOf('DgNotAttended') > -1)) {
                        document.forms[0].elements[i].checked = true;
                    }
                }
            }
            else {
                var i;
                for (i = 0; i < document.forms[0].elements.length; i++) {
                    if ((document.forms[0].elements[i].type == 'checkbox') &&
                        (document.forms[0].elements[i].name.indexOf('DgNotAttended') > -1)) {
                        document.forms[0].elements[i].checked = false;
                    }
                }
            }
        }




           

    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="CPH2" runat="Server">
    <table cellspacing="0" cellpadding="0" border="0" width="100%">
    
        <tr>
            <td valign="top" width="100%">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="20%">
                            Branch Name
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Billing Customer
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Customer Name
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Stop ID
                        </td>
                        <td class="smlheading" valign="top" width="18%">
                            Date
                        </td>
                        <td width="8%">
                            <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>&nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" width="20%">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" DataTextField="branchname"
                                DataValueField="branchid" AutoPostBack="true" Width="150px">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="Rngddlbranch" runat="server" CssClass="normalTextSmaller"
                                Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlbranch"
                                ErrorMessage="Please select Branch " Display="Dynamic"></asp:RangeValidator>
                        </td>
                        <td valign="top" width="18%">
                            <asp:DropDownList ID="ddlBillingCustomer" runat="server" CssClass="fr2" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid" AutoPostBack="True" Width="150px">
                            </asp:DropDownList>
                            <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                                Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlBillingCustomer"
                                ErrorMessage="Please select Billing Customer " Display="Dynamic"></asp:RangeValidator>
                        </td>
                        <td valign="top" width="18%">
                            <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" DataTextField="customername"
                                DataValueField="customerid" AutoPostBack="false" Width="150px">
                            </asp:DropDownList>
                          <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                                Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlcustname"
                                ErrorMessage="Please select  Customer " Display="Dynamic"></asp:RangeValidator>
                        </td>
                        <td valign="top" width="18%">
                            <asp:TextBox ID="txtcuststopid" runat="server" CssClass="fr2" MaxLength="50"> </asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="Requiredfieldvalidator2" runat="server" CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please enter Stopid" ControlToValidate="txtcuststopid"></asp:RequiredFieldValidator>											--%>
                        </td>
                        <td valign="top" width="18%">
                            <asp:TextBox ID="txtStopdate" runat="server" CssClass="fr2" MaxLength="10"> </asp:TextBox>
                            <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                                Display="Dynamic" ErrorMessage="Please enter date" ControlToValidate="txtStopdate"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                ControlToValidate="txtStopdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="None"> </asp:RegularExpressionValidator>
                        </td>
                        <td width="8%">
                            <asp:ImageButton runat="server" ID="ibsearch" ImageUrl="../images/search1.gif" AlternateText="Search"
                                AccessKey="s"  ></asp:ImageButton>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="6"><br /></td>
                    </tr>
                    <tr>
            <td height="1" width="100%"  bgcolor="#000000" colspan="6" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
        </tr>
                    
                    
                    <tr>
                        <td class="smlheading" width="100%" valign="top"  align="left"  colspan="6">
                            Reason &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;
                            Remarks &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp&nbsp&nbsp&nbsp;
                           
                        
                        </td>
                        
                    </tr>
                    <tr>
                        <td width="100%" valign="top"  align="left"  colspan="6">
                            <asp:DropDownList ID="ddlReason" runat="server" CssClass="fr2" DataTextField="rejectedreason" Width="300px"
                                DataValueField="rejectedreasonid" AutoPostBack ="True">
                            </asp:DropDownList>
                        <%--    <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                                Type="integer" MaximumValue="999999" MinimumValue="1" ControlToValidate="ddlReason"
                                ErrorMessage="Please Select Reason" Display="Dynamic"></asp:RangeValidator>--%>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:TextBox ID="txtRemarks" runat="server" Width="200" CssClass="fr2" MaxLength="500"
                                TextMode="MultiLine" > </asp:TextBox>                           
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtRemarks"  CssClass="normalTextSmaller" 
                                    Display="Dynamic" ErrorMessage="Enter upto 500 characters or less."
                                    ValidationExpression="[\s\S]{1,500}"></asp:RegularExpressionValidator>
                                     &nbsp;&nbsp;&nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;                                
                                 </td>             
                        
                    </tr>
                </table>
            </td>
        </tr>       
        
       <tr>
            <td height="1"  bgcolor="#000000" colspan="6" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1"></td>
        </tr>
        <tr>
            <td align="left" height="150" valign="top" bgcolor="#ffffff" width="100%">
                <asp:DataGrid ID="DgNotAttended" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" DataKeyField="StopId" ShowFooter="true" AutoGenerateColumns="False"
                    BorderStyle="None" CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px"
                    AllowSorting="True" BorderColor="#ffffff" AllowPaging="True" PageSize="20" PagerStyle-Mode="NumericPages">
                    <HeaderStyle Font-Bold="True" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"     Width="7%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"    Width="7%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:CheckBox TextAlign="Left" ID="chkallheader" runat="server" onclick="SelectAll(this)">
                                </asp:CheckBox>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox TextAlign="Left" ID="chkall" runat="server"></asp:CheckBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"   Width="15%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbdepslipno" CausesValidation="false" runat="server" Text='Depslipno'></asp:LinkButton>
                               <%-- <asp:ImageButton ID="ibdepslipno" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="ibdepslipno" CommandName="depslipno"
                                    OnClick="SortMe"></asp:ImageButton>--%>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:TextBox ID="txtDepositSlipno" runat="server" Width="100" CssClass="fr2" MaxLength="50" > </asp:TextBox>
                                 <asp:RegularExpressionValidator
                                ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller" Display="Dynamic"
                                ErrorMessage="Please enter only numbers" ControlToValidate="txtDepositSlipno"
                                ValidationExpression="^\d{1,20}$"></asp:RegularExpressionValidator>
                            </ItemTemplate>                     
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"   Width="15%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="15%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbranch" CausesValidation="false" runat="server" Text='Branch'
                                    CommandArgument="ibbranch" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="ibbranch" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" Width="15%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" Width="15%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lcustname" runat="server" Text='Customer Name' CommandArgument="ibcustname"
                                    CommandName="customername" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcustname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibcustname" CommandName="customername" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcustname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"    Width="15%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"   Width="15%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopname" runat="server" Text='Stop Name' CausesValidation="false"
                                    CommandArgument="ibstopname" CommandName="stopname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopname" CommandName="stopname" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                    runat="server" />
                                <asp:HiddenField ID="hdnstopid" runat="server" Value='<%#Eval("stopid")%>' />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                         <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle"    Width="15%"></HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" CssClass="grid-first-item"    Width="15%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopdesc" runat="server" Text='Location' CausesValidation="false"
                                    CommandArgument="ibstopdesc" CommandName="stopdesc" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopdesc" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopdesc" CommandName="stopdesc" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopdesc" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopdesc")%>'
                                    runat="server" />
                               
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="left">
                <asp:Label ID="lblhotkey" runat="server"></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
            <input id="lbSave" type="submit" value="Submit" name="lbSave" runat="server" Accesskey="e" >   
            <input id="Submit1" type="submit" value="Submit &amp; Exit" name="lbSubmit1" runat="server" Accesskey="e">                            
             <input id="lbCancel" causesvalidation="false" type="submit" value="Cancel" name="lbCancel" runat="server"  accesskey="e" visible="true" > 
          
            </td>          
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" runat="server" DisplayMode="List" EnableClientScript="True"
                    HeaderText="We have found following Errors." ShowSummary="True"></asp:ValidationSummary>
            </td>             
        </tr>
        <tr>
            <td class="normalTextSmaller" align="center" colspan="4">
                <asp:Label ID="lblmessage" runat="server" EnableViewState="False"></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
