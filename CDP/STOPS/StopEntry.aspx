<%@ Page Language="VB" AutoEventWireup="false" CodeFile="StopEntry.aspx.vb" Inherits="BASS.StopEntry"
    MasterPageFile="~/MPBASSMain.master" %>

<%@ Register TagPrefix="BA" TagName="PagePosition" Src="~/UserControls/pagecount.ascx" %>
<%@ Register TagPrefix="BA" TagName="STOP" Src="~/UserControls/StopEntry.ascx" %>
<asp:Content ContentPlaceHolderID="CPH1" ID="id1" runat="server">
    <img alt="" hspace="0" src="../Images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;<a
        href="../default.aspx" title="Home">Home</a></font>&nbsp;
    <img alt="" hspace="0" src="../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;E-CDP
        <img alt="" hspace="0" src="../images/arrow1.gif" border="0">&nbsp;Stop Entry&nbsp;
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" ID="Content1" runat="server">
    <script language="javascript" src="../Ajax/JS/52.js"></script>
    <script language="javascript">


     
        function openimagewindow(stopid) {
            window.open("../STOPS/StopDisplayImages.aspx?stopid=" + stopid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=800,height=400;');
            return false;
        }
        function openimagewindow1(CDPID) {
            window.open("../STOPS/Addednewfield.aspx?cdpid=" + stopid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=800,height=400;');
            return false;
        }
        function PrepareBlank()
        {
            //document.getElementById("form").target = "_blank";
            window.open("http://10.195.20.173/CDPStopEntry/");
            return false;
        }
        if(window.opener != null)
        {
            window.opener.document.getElementById("form").target = "";
        }

         function CheckTodate() {

     var fromdate = document.getElementById('<%=txtfromdate.ClientID%>');
     var todate = document.getElementById('<%=txttodate.ClientID%>');

     if (fromdate.value != "" && todate.value == "") {
         alert("Please Enter To date");
         todate.focus();
         return false;
     }

     if (todate.value != "" && fromdate.value == "") {
         alert("Please Enter From date");
         fromdate.focus();
         return false;
     }

     if (fromdate.value != "" && todate.value != "") {

         // Convert string to Date (supports dd/MM/yyyy)
         var fromParts = fromdate.value.split('/');
         var toParts = todate.value.split('/');

         var fromDt = new Date(fromParts[2], fromParts[1] - 1, fromParts[0]);
         var toDt = new Date(toParts[2], toParts[1] - 1, toParts[0]);

         // To Date cannot be earlier than From Date
         if (toDt < fromDt) {
             alert("To Date cannot be earlier than From Date");
             todate.focus();
             return false;
         }

         // Difference in days
         var diffTime = toDt.getTime() - fromDt.getTime();
         var diffDays = diffTime / (1000 * 60 * 60 * 24);

         if (diffDays > 30) {
             alert("Date range should not be more than 30 days");
             todate.focus();
             return false;
         }
     }

     return Page_ClientValidate();
 }

        function getAttendConfirm(msg) {
            if (confirm(msg) == true)
                return true;
            else
                return false;
        }

        function OpenConvertNotAttendedWindow(flg, id, msg) {
            if (confirm(msg) == true) {
                window.open("../stops/frmConvertToNotAttended.aspx?flg=" + flg + "&id=" + id, '', 'top=150,left=300,toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=500,height=500;');
                return false;
            }
            else {
                return false;
            }

        }

        function OpenConvertAttendedWindow(flg, id, msg) {
            if (confirm(msg) == true) {
                window.open("../stops/stopwin.aspx?flg=" + flg + "&id='" + id + "'", '', 'top=95,left=100,toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=1300,height=680;');
                return false;
            }
            else {
                return false;
            }

        }

        function OpenNewAttendedStopWindow() {
            window.open("../stops/frmCdpNotAttended.aspx?", '', 'top=95,left=100,toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=1000,height=680;')
            return false;
        }

        function viewcitNew(mode, branchid, Userid, billtocustomerid, customerid, rundate, stopname, routeid, cdpid, pickupdate, stopid, dslipamt, depno, dailyrunstopid, sealno) {
            //javascript: viewcitNew('Add', 42, 3, 67, '', '', 0, '', 26-08-2011, 403, 30216, 14928533, 1935051, 0)
            //alert("m=" + mode + "\n b=" + branchid + "\n bil=" + billtocustomerid + "\n cu=" + customerid + "\n rdt=" + rundate + "\n st=" + stopname + "\n r=" + routeid + "\n cd=" + cdpid + "\n pic=" + pickupdate + "\n stopid=" + stopid + "\n amt=" + dslipamt + "\n de=" + depno + "\n dr=" + dailyrunstopid + "\n sn=" + sealno);
            //javascript: viewcitNew('Add', 42, 3, 67, '', '', 0, '', 26 - 08 - 2011, 403, 30216, 14928533, 1935051, 0)
            //window.open('../CdpStopEntryNew.aspx', 'Cdp Stop Entry', 'height=' + screen.height + ',width=' + screen.width + ',resizable=yes,scrollbars=yes,toolbar=yes,menubar=yes,location=yes;')
            //window.open("../CdpStopEntryNew.aspx", '', 'top=0,left=0,toolbar=no,location=no,directories=no,status=yes,menubar=no,scrollbars=yes,resizable=yes,copyhistory=1,width=1300,height=680;')
            //alert(cdpid + " p " + pickupdate + " p " + stopid);

            window.open("CdpStopEntryNew.aspx?mode=" + mode + '&branchid=' + branchid + '&Userid=' + Userid + '&billtocustomerid=' + billtocustomerid + '&customerid=' + customerid + '&rundate=' + rundate + '&stopname=' + stopname + '&routeid=' + routeid + '&cdpid=' + cdpid + '&pickupdate=' + pickupdate + '&stopid=' + stopid + '&dslipamt=' + dslipamt + '&depno=' + depno + '&dailyrunstopid=' + dailyrunstopid + '&sealno=' + sealno
                , '', 'top=0,left=0,toolbar=no,location=no, directories=no,status=yes,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=' + screen.width + ',height=' + (screen.height - 100) + ';')

        }

   
    
    
    

    </script>
    <table cellspacing="0" cellpadding="0" border="0" width="100%" class="tan-border">
        <tr>
            <td height="1" bgcolor="#ffffff" colspan="2" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="0">
            </td>
        </tr>
        <tr>
            <td valign="top">
                <table cellspacing="2" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td class="smlheading" valign="top" width="23%">
                            Branch :
                        </td>
                        <td class="smlheading" valign="top" width="23%">
                            Customer :
                        </td>
                        <td class="smlheading" valign="top" width="23%">
                            Bill Customer :
                        </td>
                        <td class="smlheading" valign="top" width="10%">
                            Stop Id :
                        </td>
                        <td class="smlheading" valign="top" width="15%">
                            Cust Stop ID :
                        </td>
                        <td class="smlheading" valign="top" width="26%">
                            Stop Name :
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="23%">
                            <asp:DropDownList ID="ddlbranch" runat="server" CssClass="fr2" Width="90%" DataTextField="branchname"
                                DataValueField="branchid" AutoPostBack="true">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="23%">
                            <asp:DropDownList ID="ddlcustname" runat="server" CssClass="fr2" Width="90%" DataTextField="customername"
                                DataValueField="customerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="23%">
                            <asp:DropDownList ID="ddlbilltocust" runat="server" CssClass="fr2" Width="90%" DataTextField="billtocustomer"
                                DataValueField="billtocustomerid">
                            </asp:DropDownList>
                        </td>
                        <td valign="top" align="left" width="10%">
                            <asp:TextBox ID="txtstopid" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                        </td>
                        <td valign="top" align="left" width="15%">
                            <asp:TextBox ID="txtcuststopid" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                        </td>
                        <td valign="top" align="left" width="26%">
                            <asp:TextBox ID="txtstopname" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td class="smlheading" colspan="6" valign="top" width="100%">
                            <table width="100%" cellpadding="0" border="0" cellspacing="0">
                                <tr>
                                    <td width="10%" class="smlheading" valign="top">
                                        From Date :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        To Date :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        Slip No.:
                                    </td>
                                    <td width="15%" class="smlheading" valign="top">
                                        Dealer Code :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        Seal No. :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        Status :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        Discrepancy Entry :
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        Stop Type :
                                    </td>
                                    <td width="15%">
                                        <asp:Label ID="lblsearch" runat="server" Visible="False"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:TextBox ID="txtfromdate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revedt" runat="server" CssClass="normalTextSmaller"
                                            ControlToValidate="txtfromdate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                            ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic"> </asp:RegularExpressionValidator>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:TextBox ID="txttodate" runat="server" CssClass="fr2" Width="75px" MaxLength="10"> </asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" CssClass="normalTextSmaller"
                                            ControlToValidate="txttodate" ValidationExpression="(((0[1-9]|[12][0-9]|3[01])([/])(0[13578]|10|12)([/])(\d{4}))|(([0][1-9]|[12][0-9]|30)([/])(0[469]|11)([/])(\d{4}))|((0[1-9]|1[0-9]|2[0-8])([/])(02)([/])(\d{4}))|((29)(\.|-|\/)(02)([/])([02468][048]00))|((29)([/])(02)([/])([13579][26]00))|((29)([/])(02)([/])([0-9][0-9][0][48]))|((29)([/])(02)([/])([0-9][0-9][2468][048]))|((29)([/])(02)([/])([0-9][0-9][13579][26])))"
                                            ErrorMessage=" Date Formate(DD/MM/YYYY)" Display="Dynamic"> </asp:RegularExpressionValidator>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:TextBox ID="txtslipno" runat="server" Width="75px" CssClass="fr2" MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="15%" class="smlheading" valign="top">
                                        <asp:TextBox ID="txtdealercode" runat="server" Width="75px" CssClass="fr2" MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:TextBox ID="txtsealno" runat="server" Width="75px" CssClass="fr2" MaxLength="10"> </asp:TextBox>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:DropDownList ID="ddlstatus" runat="server">
                                            <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Attended" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Not Attended" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:DropDownList ID="ddlDicrepEntry" runat="server">
                                            <asp:ListItem Text="All" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Pending" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Completed" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td width="10%" class="smlheading" valign="top">
                                        <asp:DropDownList ID="ddlStopType" runat="server">
                                            <asp:ListItem Text="All" Value="0" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="Burial" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Non Burial" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td width="15%">
                                        <asp:ImageButton runat="server" ID="ibsearch" AccessKey="S" ImageUrl="../images/search1.gif"
                                            AlternateText="Search"></asp:ImageButton>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" valign="top" bgcolor="#ffffff">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="1" colspan="2" bgcolor="#000000" valign="top">
                <img src="<%=Application("APPLICATION_PATH")%>/images/0x0.gif" border="0" height="1">
            </td>
        </tr>
        <tr>
            <td height="300" valign="top" colspan="2" bgcolor="#ffffff">
                <asp:DataGrid ID="dgcdp" DataKeyField="cdpid" runat="server" Width="100%" HeaderStyle-BackColor="#eeeeee"
                    EnableViewState="True" ShowFooter="true" AutoGenerateColumns="False" BorderStyle="None"
                    CellPadding="2" CellSpacing="0" Font-Names="verdana" BorderWidth="0 px" AllowSorting="True"
                    BorderColor="#ffffff" AllowPaging="True">
                    <HeaderStyle Font-Bold="True" Width="80px" CssClass="grid-header"></HeaderStyle>
                    <PagerStyle CssClass="smlheading"></PagerStyle>
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <Columns>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle CssClass="grid-edit-column" Width="10%"></ItemStyle>
                            <HeaderTemplate>
                                <asp:HyperLink runat="server" Visible="false" ID="hlBurialdiscrepancy"></asp:HyperLink>
                                <a runat="server" id="acatm" visible="false" >
                                    <img alt="Add" src="../images/new.gif" border="0"  ></a>
                                <asp:ImageButton  OnClientClick="return PrepareBlank();" ID="ImgAddNew" runat="server"
                                    ToolTip="Add New ECDP" ImageUrl="../images/new.gif" />
                                <a runat="server" id="acatmnew"  >
                                    <img alt="Add New" src="../images/copy.gif"  border="0"></a>
                                <asp:ImageButton PostBackUrl="../STOPS/frmCdpNotAttended.aspx" ID="imgAddNotAttended"
                                    runat="server" ToolTip="Add Not Attended Stops." ImageUrl="../images/note_new.gif" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <img runat="server" id="imgdt" src="../images/icon_detail.gif" style="cursor: hand"
                                    visible='<%#Session("ISViewInfo")%>' title="Click For Detail" />

                                <asp:HyperLink runat="server" ImageUrl="~/Images/icon-pencil.gif" Visible='<%#Session("IsEditAllowed")%>'
                                    ID="hledit"></asp:HyperLink>
                                <asp:HyperLink runat="server" ID="hldiscrepancy"></asp:HyperLink>


                                <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../images/icon-delete.gif"
                                    AlternateText="Delete" CommandName="Delete" CausesValidation="False" ID="cmddel">
                                </asp:ImageButton>



                                <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../Images/callback.gif"
                                    Visible="False" AlternateText="Convert to Attended Stop" CommandName="attended"
                                    CausesValidation="False" ID="imgConvertAttended"></asp:ImageButton>
                                <asp:ImageButton runat="server" EnableViewState="true" ImageUrl="../Images/b_redo.gif"
                                    Visible="False" AlternateText="Convert to Not Attended Stop" CommandName="notattended"
                                    CausesValidation="False" ID="imgConvertNotAttended"></asp:ImageButton>
                                <asp:ImageButton ID="ImageButtonview" Width="20" Height="15" CausesValidation="false"
                                    Visible="true" ToolTip="image" CommandName="stopimageview" runat="server" ImageUrl="../images/imageview.png">
                                </asp:ImageButton>
                                <%-- <asp:ImageButton ID="h1added" Width="20" Height="15"  CausesValidation="false" Visible="true" ToolTip="Added DFS Details"
                                    CommandName="addeddfs"   runat="server" ImageUrl="../images/new.gif"></asp:ImageButton>--%>
                                <asp:HyperLink runat="server" ID="h1added"></asp:HyperLink>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="9%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="9%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lbranch" CausesValidation="false" runat="server" Text='Branch'
                                    CommandArgument="ibbranch" CommandName="branchname" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibbranch" CausesValidation="false" runat="server" AlternateText="Sort"
                                    ImageUrl="../images/up.gif" Visible="false" CommandArgument="ibbranch" CommandName="branchname"
                                    OnClick="SortMe"></asp:ImageButton>
                                <asp:Label ID="lblbranchidrd" Visible="false" runat="server" />
                                <asp:Label ID="Labeldepno" Visible="false" runat="server" />
                                <asp:Label ID="Labelsealno" Visible="false" runat="server" />
                                <asp:Label ID="Labelstopid" Visible="false" runat="server" />
                                <asp:Label ID="Labelbilltocust" Visible="false" runat="server" />
                                <asp:Label ID="Labelcustomerid" Visible="false" runat="server" />
                                <asp:Label ID="Labelrouteid" Visible="false" runat="server" />
                                <asp:Label ID="Labeldailyrunstopid" Visible="false" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcdpid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "cdpid")%>'
                                    runat="server" />
                                <asp:Label ID="lblisattended" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "isattended")%>'
                                    runat="server" />
                                <asp:Label ID="lblbranch" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "branchname")%>'
                                    runat="server" />
                                <asp:Label ID="lblbranchid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "branchid")%>'
                                    runat="server" />
                                <asp:Label ID="lbldep" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "depslipno")%>'
                                    runat="server" />
                                <asp:Label ID="lblseal" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "sealno")%>'
                                    runat="server" />
                                <asp:Label ID="lblstopidpk" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "stopid")%>'
                                    runat="server" />
                                <asp:Label ID="Lblbiltocustomerid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "billtocustomerid")%>'
                                    runat="server" />
                                <asp:Label ID="Lblcustomerid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "customerid")%>'
                                    runat="server" />
                                <asp:Label ID="Lblrouteid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "routeid")%>'
                                    runat="server" />
                                <asp:Label ID="Lbldailyrunstopid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "dailyrunstopid")%>'
                                    runat="server" />
                                <asp:Label ID="Lblsourceid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "sourceid")%>'
                                    runat="server" />
                                <asp:Label ID="lblisclose" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "isclose")%>'
                                    runat="server" />
                                <asp:Label ID="lblphotoid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "PhotoID")%>'
                                    runat="server" />
									 <asp:Label ID="lblstoptypeid" Visible="false" Text='<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="6%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopid" runat="server" Text='Stop ID' CausesValidation="false"
                                    CommandArgument="ibstopid" CommandName="stopid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopid" CommandName="stopid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopid" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="8%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lcuststopid" runat="server" Text='Cust Stop ID' CausesValidation="false"
                                    CommandArgument="ibcuststopid" CommandName="customerunid" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibcuststopid" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibcuststopid" CommandName="customerunid" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblcuststopid" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "customerunid")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="7%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="7%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="islipno" runat="server" Text='Dep Slipno' CausesValidation="false"
                                    CommandArgument="ibslipno" CommandName="depslipno" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibslipno" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibslipno" CommandName="slipno" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbldepslipno" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "depslipno")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="13%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="13%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lstopname" runat="server" Text='Stop Name' CausesValidation="false"
                                    CommandArgument="ibstopname" CommandName="stopdesc" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibstopname" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibstopname" CommandName="stopdesc" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblstopname" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "stopdesc")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="8%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="8%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lpickupdate" runat="server" Text='Pickup Date' CausesValidation="false"
                                    CommandArgument="ibpickupdate" CommandName="pickupdate" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibpickupdate" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibpickupdate" CommandName="pickupdate" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblpickupdate" CssClass="normalTextSmaller" Text='<%#GetDate(DataBinder.Eval(Container,"DataItem.pickupdate"))%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="left" CssClass="grid-header" Width="10%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="left" VerticalAlign="Top" Width="10%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="laddedon" runat="server" Text='Added On' CausesValidation="false"
                                    CommandArgument="ibaddedon" CommandName="addedon" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibaddedon" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibaddedon" CommandName="addedon" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbladdedon" CssClass="normalTextSmaller" Text='<%#DataBinder.Eval(Container,"DataItem.addedon")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" CssClass="grid-header" Width="6%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="ldslip" runat="server" Text='Slip Amt' CausesValidation="false"
                                    CommandArgument="ibdslip" CommandName="TotalAmtDS" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibdslip" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibdslip" CommandName="TotalAmtDS" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lbldslip" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "TotalAmtDS")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" CssClass="grid-header" Width="6%" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" VerticalAlign="Top" Width="6%" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <asp:LinkButton ID="lphy" runat="server" Text='Phy. Amt' CausesValidation="false"
                                    CommandArgument="ibphy" CommandName="TotalAmtPC" OnClick="SortMe"></asp:LinkButton>
                                <asp:ImageButton ID="ibphy" runat="server" AlternateText="Sort" ImageUrl="../images/up.gif"
                                    Visible="false" CommandArgument="ibphy" CommandName="TotalAmtPC" CausesValidation="False"
                                    OnClick="SortMe"></asp:ImageButton>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblphy" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "TotalAmtPC")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" Width="4%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" Width="4%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <font size="2">
                                    <asp:Label ID="lbldiff" CssClass="normalTextBigBold" Text="Diff" runat="server"></asp:Label></font>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="txtdiff" CssClass="normalTextsmallerBold" runat="server" ForeColor="red"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" Width="4%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" Width="4%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <font size="2">
                                    <asp:Label ID="lbldisc" CssClass="normalTextBigBold" Text="Disc." runat="server"></asp:Label></font>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="txtdisc" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "descripAmt")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" Width="2%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" Width="2%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <font size="2">
                                    <asp:Label ID="lblType" CssClass="normalTextBigBold" Text="Type" runat="server"></asp:Label></font>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="txtType" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "stoptype")%>'
                                    runat="server" />
                                <asp:Label ID="txtoperator" Visible="false" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "operator1")%>'
                                    runat="server" />
                                <asp:Label ID="txtbranchdayend" Visible="false" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "branchdayend")%>'
                                    runat="server" />
                                <asp:Label ID="txtstatusid" Visible="false" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "statusid")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn>
                            <HeaderStyle HorizontalAlign="right" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" Width="6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <font size="2">
                                    <asp:Label ID="lblentryfrom" CssClass="normalTextBigBold" Text="Entry From" runat="server"></asp:Label></font>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="entryfrom" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "entryfrom")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false">
                            <HeaderStyle HorizontalAlign="right" Width="6%" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="right" Width="6%" VerticalAlign="Top" CssClass="grid-first-item">
                            </ItemStyle>
                            <HeaderTemplate>
                                <font size="2">
                                    <asp:Label ID="lblActive" CssClass="normalTextBigBold" Text="Active" runat="server"></asp:Label></font>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:Label ID="entryActive" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "Active")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
                <div id="oDiv" style="left: 100px; visibility: hidden; position: absolute; top: 4px;">
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:ValidationSummary ID="vsmessage" CssClass="normalTextSmaller" runat="server"
                    DisplayMode="BulletList" EnableClientScript="True" HeaderText="We have found following Errors."
                    ShowSummary="True"></asp:ValidationSummary>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <table cellspacing="0" cellpadding="0" border="0" width="100%">
                    <tr>
                        <td width="100%" valign="bottom">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tr>
                                    <td width="100%">
                                        <BA:PagePosition ID="PagePosition" Visible="True" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td width="100%" colspan="4">
                <table cellspacing="2" cellpadding="3" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" colspan="4">
                            <input id="lbPending" visible="false" type="button" value="View Pending Calls" name="lbsubmit"
                                onclick="javascript:viewPending(1)" runat="server" />
                            <input id="lbcomplete" type="button" value="View Completed Calls" onclick="javascript:viewComplete(1)"
                                name="lbSave" runat="server">&nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2" align="center">
                <!--#Include virtual="../includes/hotkeylist.inc"-->
            </td>
        </tr>
    </table>

  <ajaxToolkit:ToolkitScriptManager ID="toolkitScriptManager1" runat="server"></ajaxToolkit:ToolkitScriptManager>
    <asp:Label  ID="btnShow" runat="server" />

    <!-- ModalPopupExtender -->
    <ajaxToolkit:modalpopupextender id="mp1" runat="server" popupcontrolid="Panel1" targetcontrolid="btnShow"
        backgroundcssclass="modalBackground">
</ajaxToolkit:modalpopupextender>
     <asp:Panel ID="Panel1" runat="server" BackColor="#D8D8D8" Height="90px" Width="300px"
        Style="display: none; margin-right: 150px; border: Solid 3px #002b80;">
        <table style="width: 100%; height: 50px; margin-left: 0px;
            cellpadding="10" cellspacing="10">
            <tr>
            <td>
            Reason:
            </td>
            <td>
            <asp:DropDownList runat="server" ID="ddlReason">
            <asp:ListItem Text="--Select--" Value="0" Selected="True"></asp:ListItem>
            <asp:ListItem Text="Wrong Client Code" Value="1" ></asp:ListItem>
            <asp:ListItem Text="Wrong Stop ID" Value="2" ></asp:ListItem>
            <asp:ListItem Text="Wrong Pickup Code"  Value="3"></asp:ListItem>
            <asp:ListItem Text="Wrong Deposit Slip No."  Value="4"></asp:ListItem>
            <asp:ListItem Text="Wrong HCI No."  Value="5"></asp:ListItem>
            <asp:ListItem Text="Wrong Seal No."  Value="9"></asp:ListItem>
            <asp:ListItem Text="Wrong Pickup Amount"  Value="6"></asp:ListItem>
            <asp:ListItem Text="Wrong Denominations"  Value="7"></asp:ListItem>
            <asp:ListItem Text="Add New Deposit Slip"  Value="8"></asp:ListItem>
            </asp:DropDownList>
            </td>
            </tr>
            <tr>
           <td></td>
            <td colspan="2">
            
            <asp:Button runat="server" ID="BtnReason" Text="Delete" Width="70px" />
            
            &nbsp; <asp:Button runat="server" ID="btnClose" Text="Close" Width="70px"  />
            </td>

            <td>
            
            </td>
            </tr>
        </table>
        
    </asp:Panel>
    <!-- ModalPopupExtender -->

</asp:Content>
