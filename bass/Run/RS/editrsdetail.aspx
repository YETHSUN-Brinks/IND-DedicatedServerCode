<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editrsdetail" CodeFile="editrsdetail.aspx.vb"
    MasterPageFile="~/MPBASSMain.master" %>
<%@ Register TagPrefix="BA" TagName="AtmCencon" Src="~/UserControls/atmcencon.ascx" %>
<%@ Register TagPrefix="BA" TagName="AtmSng" Src="~/UserControls/atmsng.ascx" %>
<%@ Register TagPrefix="BA" TagName="AtmSecur" Src="~/UserControls/atmsecuram.ascx" %>
<%@ Register TagPrefix="BA" TagName="AtmCRM" Src="~/UserControls/atmCRM.ascx" %>
<%@ Register TagPrefix="BA" TagName="cdp" Src="~/UserControls/AllService.ascx" %>
<%@ Register TagPrefix="BA" TagName="kiosk" Src="~/UserControls/kiosk.ascx" %>
<%@ Register TagPrefix="BA" TagName="IAC" Src="~/UserControls/IACDelivery.ascx" %>
<%@ Register TagPrefix="BA" TagName="IACPickup" Src="~/UserControls/IACPickup.ascx" %>
<%@ Register TagPrefix="BA" TagName="BGS" Src="~/UserControls/BGS.ascx" %>
<%@ Register TagPrefix="BA" TagName="Burial" Src="~/UserControls/Burial.ascx" %>
<%@ Register TagPrefix="BA" TagName="BNA" Src="~/UserControls/BNA.ascx" %>
<%@ Register TagPrefix="BA" TagName="BNABGVS" Src= "~/UserControls/BGVS.ascx"%>
<%@ Register TagPrefix="BA" TagName="DCV" Src= "~/UserControls/DCV.ascx"%>
<%@ Register TagPrefix="BA" TagName="ADHOCCIT" Src= "~/UserControls/AdhocCIT.ascx"%>
<asp:Content ContentPlaceHolderID="CPH1" runat="server" ID="c1">
    &nbsp;&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
        face="arial" size="1">&nbsp;<a title="Home" href="../../default.aspx">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font face="arial" size="1">&nbsp;Route
                Sheet&nbsp;<img alt="" hspace="0" src="../../images/arrow1.gif" border="0"><font
                    face="arial" size="1">&nbsp;Route Sheet Update </font></font>
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <script language="javascript">
        function OpenWindow1(flg, did, daid) {
            window.open("../DR/AtmTransfer.aspx?flg1=2&flg=" + flg + "&did=" + did + "&daid=" + daid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=850,height=500;');
            return false;
        }
        function openflmcalldetailswindow(flmcallid) {
            window.open("./flmcalldetailspopup.aspx?flmcallid=" + flmcallid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1040,height=600;');
            return false;
        }
        function openimagewindow(atmid, stoptype) {
            //window.open("../../FrmDisplayImages.aspx?atmid=" + atmid + "&stoptype=" + stoptype, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=1040,height=600;');

            window.open("../../StopDisplayImages.aspx?stopid=" + atmid, '', 'top=100,left=100,toolbar=no,location=no,directories=no,status=no,menubar=no,scrollbars=yes,resizable=no,copyhistory=1,width=800,height=400;');
            return false;
        }
        function getconfirmDelete() {
            //alert("Hiiii");
            var AtmNam = document.getElementById("ctl00_CPH2_dgrs_ctl02_lblatmno");
            //alert(AtmNam.innerText);
            //var atm = AtmNam.innerText
            var atm = "";
            if (confirm("Do you want to ReOpen Cancel " + atm + " Call ?") == true)
                return true;
            else
                return false;
        }
    </script>
    <table class="tan-border" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label>
            </td>
            <asp:Label ID="lblDailyrunid" runat="server" Visible="false"></asp:Label>
            <asp:Label ID="lblStartTime" runat="server" Visible="false"></asp:Label>
        </tr>
        <tr>
            <td valign="top" width="100%" style="height: 92px">
                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Branch</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblbranch" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Run Number </span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblruno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Run Date</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblrundate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Route</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblroute" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%" style="height: 20px">
                            <span class="normalTextSmallerBold">Route Start Date Time</span>
                        </td>
                        <td valign="top" align="left" width="25%" style="height: 20px">
                            <asp:Label ID="txtstartdate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="txtstarttime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                        <td valign="top" align="left" width="25%" style="height: 20px">
                            <span class="normalTextSmallerBold">Route Stop Date Time</span>
                        </td>
                        <td valign="top" align="left" width="25%" style="height: 20px">
                            <asp:Label ID="txtstopdate" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="txtstoptime" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Run Start K.M.</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblstartkm" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Run Stop K.M.</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblstopkm" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Vehicle No</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblvehicleno" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                            <asp:Label ID="lblvehicleid" runat="server" CssClass="normalTextSmallerBold" Visible="false"></asp:Label>
                            <asp:Label ID="lblbranchid" runat="server" CssClass="normalTextSmallerBold" Visible="false"></asp:Label>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <span class="normalTextSmallerBold">Vehicle Type</span>
                        </td>
                        <td valign="top" align="left" width="25%">
                            <asp:Label ID="lblvehicletype" runat="server" CssClass="normalTextSmallerBold"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td bgcolor="#0066cc" colspan="2" height="0">
                <img height="0" src="../../images/0x0.gif" border="0">
            </td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <table cellspacing="2" cellpadding="1" width="100%" border="0">
                    <tr>
                        <td valign="top" width="60%">
                            <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                <tr>
                                    <td valign="top">
                                        <asp:DataGrid ID="dgrsatm" runat="server" Width="100%" BorderColor="White" BorderStyle="Outset"
                                            CellPadding="2" Font-Names="verdana" AutoGenerateColumns="False" HeaderStyle-BackColor="#eeeeee"
                                            DataKeyField="atmid">
                                            <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                                            <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                                            <Columns>
                                                <asp:TemplateColumn HeaderStyle-Width="25%">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnselect" Text='Select' runat="server" CausesValidation="False"
                                                            CommandName="select"></asp:Button>
                                                        <asp:HyperLink ID="hlcancel" Text='Cancel Atm' Visible='<%# Session("IsCancelAtm")%>'
                                                            ImageUrl="../../images/icon-pencil-x.gif" CssClass="normaltextsmaller" runat="server"></asp:HyperLink>
                                                        <asp:ImageButton runat="server" ImageUrl="~/Images/action_forward.gif" AlternateText="Atm/Stop Transfer"
                                                            CommandName="Transfer" CausesValidation="False" EnableViewState="false" ID="imtransfer"
                                                            Visible="false"></asp:ImageButton>
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="Atm Id/Stop" HeaderStyle-Width="20%">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblatm1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblbilltocust" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblfrequency" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "frequency")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblstatus" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "statusid")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblatm" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmnumber")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lbldratmid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "dailyrunatmid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblupperlockid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "upperlockid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lbllowerlockid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "lowerlockid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblvehicletypeid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vehicletypeid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblisamtrequired" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isamtrequired")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lbloperatorrsatm" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "operator")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblisotccloserequired" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isotccloserequired")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lbllocationaddress" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "locationaddres")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblsubstoptypeid" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "substoptypeid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblsubstoptype" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "substoptype")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lbladhoc_pickupdailyrunstopid" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "adhoc_pickupdailyrunstopid")%>'
                                                            runat="server" />
                                                        <asp:Label Visible="False" ID="lblAdhoc_Activity" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "adhoc_activityType")%>'
                                                            runat="server" />
                         
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="Atm Site/Stop Name" HeaderStyle-Width="35%">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblatmsite" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmsite")%>'
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="A.T." Visible="False">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblarivaltime" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "arrivaltime") %>'
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="D.T." Visible="False">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldeparturetime" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "departuretime") %>'
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="Atm Off 1" HeaderStyle-Width="20%">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblatmofficer1" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer1name")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblatmofficer1id" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer1id")%>'
                                                            Visible="false" runat="server" />
                                                        <asp:Label ID="lblatmofficer2id" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer2id")%>'
                                                            Visible="false" runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                                <asp:TemplateColumn HeaderText="Service" Visible="false">
                                                    <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                    </HeaderStyle>
                                                    <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                    </ItemStyle>
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblsrvgrpid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicegroupid")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblserviceid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetypeid")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblservice" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "servicetype")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lbldramt" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmamount")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblstid" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stoptypeid")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblrepleamount" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "repleamount")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblswapamount" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "swapamount")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblatmstop" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "StopAtm")%>'
                                                            runat="server" />
                                                        <asp:Label ID="lblisroutestarted" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isroutestarted")%>'
                                                            runat="server" />
                                                    </ItemTemplate>
                                                </asp:TemplateColumn>
                                            </Columns>
                                        </asp:DataGrid>
                     <%-- BGVS GRIDVIEW --%>
                                              <table cellspacing="2" cellpadding="1" width="100%" border="0">
                                            <tr>
                                                <td>
                                                    <asp:GridView ID="dgCaseDetails" runat="server" AutoGenerateColumns="false" Visible="false"
                                                        EmptyDataText="No records has been added." Width="610px" OnRowDataBound="dgCaseDetails_RowDataBound">
                                                        <AlternatingRowStyle CssClass ="grid-alternate-item" />                                                        <Columns>
                                                            <asp:TemplateField HeaderStyle-Width="25%">
                                                                <HeaderStyle HorizontalAlign="left" CssClass="grid-header" VerticalAlign="Middle">
                                                                </HeaderStyle>
                                                                <ItemStyle HorizontalAlign="left" CssClass="grid-edit-column" VerticalAlign="Top">
                                                                </ItemStyle>
                                                               <%-- <ItemTemplate>
                                                                 <asp:Label ID="lblCaseid" CssClass="normalTextSmaller" Visible="false" Text ='<%# Eval("caseid") %>'
                                                            runat="server" />
                                                                </ItemTemplate>--%>
                                                                <ItemTemplate>
                                                                    <asp:Button ID="btnselect" Text='Select' runat="server" CausesValidation="False"
                                                                        CommandName="Select" CommandArgument ='<%# Eval("caseid") %>'  OnClick = "btnselect_Click"></asp:Button>
                                                                    <asp:HyperLink ID="hlcancelCase" ToolTip ="Cancel Case" Text='Cancel Case' Visible='<%# Eval("caseid")%>' NavigateUrl='<%# Eval("caseid", "CaseCancel.aspx?CaseId={0}") %>'
                                                                        ImageUrl="../../images/icon-pencil-x.gif" CssClass="normaltextsmaller" runat="server"></asp:HyperLink>
                                                                    <asp:ImageButton runat="server" ImageUrl="~/Images/action_forward.gif" AlternateText="Atm/Stop Transfer"
                                                                        CommandName="Transfer" CausesValidation="False" EnableViewState="false" ID="imtransfer"
                                                                        Visible="false"></asp:ImageButton>
                                                                </ItemTemplate>
                                                                
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText ="CaseId">
                                                            <ItemTemplate> <asp:Label ID="lblCaseid" CssClass="normalTextSmaller"  Text ='<%# Eval("caseid") %>'
                                                            runat="server" /></ItemTemplate>
                                                            </asp:TemplateField>
                                                             <asp:TemplateField HeaderText ="Entity Name">
                                                                 <ItemTemplate> <asp:Label ID="lblcustname" CssClass="normalTextSmaller" Text ='<%# Eval("customername") %>'
                                                            runat="server" /></ItemTemplate>
                                                             </asp:TemplateField>
                                                              <asp:TemplateField HeaderText ="AtmOfficer">
                                                                  <ItemTemplate> <asp:Label ID="lblatmoff" CssClass="normalTextSmaller" Text ='<%# Eval("Name") %>'  
                                                            runat="server" /></ItemTemplate>
                                                             </asp:TemplateField>
                                 <asp:TemplateField HeaderText ="Status">
                                                                  <ItemTemplate> <asp:Label ID="Lblstatus" CssClass="normalTextSmaller" Text ='<%# Eval("StatusName") %>'  
                                                            runat="server" /></ItemTemplate>
                                                             </asp:TemplateField>
                                                               <asp:TemplateField Visible ="false">
                                                                  <ItemTemplate> <asp:Label ID="lblarrivaldate" CssClass="normalTextSmaller" Visible="false" Text ='<%# Eval("arrivaltime") %>'  
                                                            runat="server" /></ItemTemplate>
                                                             </asp:TemplateField>
                                                               <asp:TemplateField Visible ="false">
                                                                  <ItemTemplate> <asp:Label ID="lbldeparturedate" CssClass="normalTextSmaller" Visible="false" Text ='<%# Eval("departuretime") %>'  
                                                            runat="server" /></ItemTemplate>
                                                             </asp:TemplateField>
                                                          
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                        <%-- END--%>
                                    </td>
                                </tr>
                                <tr>
                                   <td valign="bottom" align="right">
                                    <%--add for BGVS--%>
                                       <asp:Button ID="btnaddorder" CausesValidation="false" runat="server" Text="Add Order to DailyRun">
                                        </asp:Button>
                                     <asp:Button ID="btnaddcase" CausesValidation="false" runat="server" Visible="false" Text="Add Case to DailyRun">
                                        </asp:Button>
                                        <asp:Button ID="btnaddatm" CausesValidation="false" runat="server" Text="Add Atm to DailyRun">
                                        </asp:Button>
                                        <asp:Button ID="btnaddstop" CausesValidation="false" runat="server" Text="Add Stop to DailyRun">
                                        </asp:Button>
                                       <asp:Button ID="btnaddadhocstop" CausesValidation="false" runat="server" Text="Add Adhoc Stop to DailyRun">
                                        </asp:Button>
                                        <asp:HyperLink ID="Hyperlink1" runat="server" CssClass="normaltextsmaller" Text="Vehicle Break Down"
                                            ImageUrl="../../images/Car_breaks.gif"></asp:HyperLink>
                                        <asp:ImageButton runat="server" ImageUrl="~/Images/action_forward.gif" AlternateText="Atm/Stop Transfer"
                                            CommandName="Transfer" CausesValidation="False" ID="imbtransfer" Visible='<%# Session("IsAtmTransfer") %>'>
                                        </asp:ImageButton>&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td width="40%" valign="top">
                            <BA:AtmCencon ID="ATMC" runat="server" Visible="false"></BA:AtmCencon>
                            <BA:AtmSng ID="ATMS" runat="server" Visible="false"></BA:AtmSng>
                            <BA:AtmSecur ID="AtmSecur" runat="server" Visible="false"></BA:AtmSecur>
                            <BA:AtmCRM ID="AtmCRM" runat="server" Visible="false"></BA:AtmCRM>
                            <BA:cdp ID="CIT" runat="server" Visible="false"></BA:cdp>
                            <BA:kiosk ID="ATMK" runat="server" Visible="false"></BA:kiosk>
                            <BA:IAC ID="IAC" runat="server" Visible="false"></BA:IAC>
                            <BA:IACPickup ID="IACPickup" runat="server" Visible="false"></BA:IACPickup>
                            <BA:BGS ID="BGS" runat="server" Visible="false"></BA:BGS>
                            <BA:Burial ID="Burial" runat="server" Visible="false" ></BA:Burial>
                            <BA:BNA ID="BNA" runat="server" Visible="false" ></BA:BNA>
                            <BA:DCV ID="DCV" runat="server" Visible="false" ></BA:DCV>
                            <BA:ADHOCCIT ID="AdhocCIT" runat="server" Visible="false"></BA:AdhocCIT>
                <%--  Added by Aakash--%>
                            <BA:BNABGVS ID="bgvsdetails" runat="server" Visible="false"></BA:BNABGVS>
                           <%--  End--%>
                            <asp:Label ID="LblStopStatus" CssClass="normaltextsmaller" ForeColor="red" Text="The Stop or Atm is Cancel By " 
                                runat="server" Font-Size="Medium" Visible="false"></asp:Label>
                                <asp:HiddenField ID="HdnBranchid" Value="0" runat="server" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td valign="top" width="100%">
                <asp:DataGrid ID="dgrs" runat="server" Width="100%" BorderColor="White" BorderStyle="None"
                    CellPadding="2" DataKeyField="dailyrunatmid" Font-Names="verdana" AutoGenerateColumns="False"
                    HeaderStyle-BackColor="#eeeeee">
                    <AlternatingItemStyle CssClass="grid-alternate-item"></AlternatingItemStyle>
                    <HeaderStyle Font-Bold="True" CssClass="grid-header" BackColor="#EEEEEE"></HeaderStyle>
                    <Columns>
                        <asp:TemplateColumn HeaderText="Edit">
                            <HeaderStyle HorizontalAlign="Center" Width="50px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemTemplate>
                                <asp:ImageButton ID="ibedit" Visible="true" CausesValidation="false" CommandName="Edit"
                                    runat="server" ImageUrl="../../images/icon-pencil.gif"></asp:ImageButton>
                                <asp:ImageButton ID="ibReopen" CausesValidation="false" Visible="False" ToolTip="ReOpen"
                                    CommandName="ReOpen" runat="server" ImageUrl="../../images/ReOpen.gif"></asp:ImageButton>
                                <asp:ImageButton ID="ibflmcall" Width="20" Height="15" CausesValidation="false" Visible="false"
                                    ToolTip="FLM Call" CommandName="FLMcall" runat="server" ImageUrl="../../images/iconatm.png">
                                </asp:ImageButton>
                                <asp:ImageButton ID="ImageButtonview" Width="20" Height="15" CausesValidation="false"
                                    Visible="true" ToolTip="image" CommandName="atmimageview" runat="server" ImageUrl="../../images/imageview.png">
                                </asp:ImageButton>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="ATM / CIT / BGS">
                            <HeaderStyle HorizontalAlign="Center" Width="160px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle Width="160px" CssClass="grid-edit-column" VerticalAlign="Top"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblatmno" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmnumber")%>'>
                                </asp:Label>
                                <asp:Label ID="lbloperatorrs" Visible="False" CssClass="normalTextSmaller" runat="server"  Text='<%# DataBinder.Eval(Container.DataItem,"operator")%>'>
                                </asp:Label>
                                <asp:Label Visible="False" ID="lblatmstatus" CssClass="normalTextSmaller" Text='<%# DataBinder.Eval(Container.DataItem, "atmstatusid")%>'
                                    runat="server" />
                                <asp:Label ID="lblu" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.upperlockid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblbilltocust" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "billtocustomer")%>'
                                    runat="server" />
                                <asp:Label ID="lblatmid" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmid")%>'
                                    runat="server" />
                                <asp:Label ID="lbll" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.lowerlockid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblvehicletypeid1" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.vehicletypeid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblshipmenttypeid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.shipmenttypeid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblruntypeid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.runtypeid")%>'>
                                    
                                </asp:Label>
                                <asp:Label ID="lblflmcallid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.flmcallid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblcustomername" CssClass="normalTextSmaller" Visible="false" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "customername")%>'
                                                            runat="server" />
                                <asp:Label Visible="False" ID="lbllocationaddress" CssClass="normalTextSmaller"
                                                            Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "locationaddres")%>'
                                                            runat="server" />
                                <asp:Label ID="lblatm1" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopname")%>'
                                                            runat="server" />
                                <asp:Label ID="lblstopdesc" Visible="false" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "stopdesc")%>'
                                                            runat="server" />
                                <asp:Label Visible="False" ID="lblsubstoptypeid" CssClass="normalTextSmaller"
                                    Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "substoptypeid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblsubstoptype" CssClass="normalTextSmaller"
                                    Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "substoptype")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lbladhoc_pickupdailyrunstopid" CssClass="normalTextSmaller"
                                    Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "adhoc_pickupdailyrunstopid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblAdhoc_Activity" CssClass="normalTextSmaller"
                                    Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "adhoc_activityType")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn Visible="false" HeaderText="Atm Off 1">
                            <HeaderStyle HorizontalAlign="Center" Width="160px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle Width="160px" CssClass="grid-edit-column" VerticalAlign="Top"></ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblatmo1" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmofficer1name")%>'>
                                </asp:Label>
                                <asp:Label ID="lblatmoffid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer1id")%>'
                                    Visible="false" runat="server" />
                                <asp:Label ID="lblatmoff2id" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "atmofficer2id")%>'
                                    Visible="false" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Arrival T">
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="90px" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="Label1" CssClass="normalTextSmaller" runat="server" Text='<%#GetDateTime(DataBinder.Eval(Container, "DataItem.arrivaltime")) %>'></asp:Label>
                                <asp:Label Visible="false" ID="lblarivalt" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.arrivaltime") %>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Dept Time">
                            <HeaderStyle HorizontalAlign="Center" Width="100px" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" Width="90px" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="dept" CssClass="normalTextSmaller" runat="server" Text='<%# GetDateTime(DataBinder.Eval(Container, "DataItem.departuretime"))%>'></asp:Label>
                                <asp:Label Visible="false" ID="lbldepttime" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.departuretime")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Km"  >
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblkilom" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.km")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="End KM"  >
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblendkm" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.endkm")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Service" Visible="true">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblser" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.servicetype")%>'>
                                </asp:Label>
                                <asp:Label ID="lblserid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.servicetypeid")%>'>
                                </asp:Label>
                                <asp:Label Visible="False" ID="lbisamtrequired" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isamtrequired")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblisotccloserequired" CssClass="normalTextSmaller"
                                    Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "isotccloserequired")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Close Seal" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblcloses" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.closeseal")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Audit Count" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblauditc" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.auditcount")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Comodity" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblcomodity" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.comodity")%>'>
                                </asp:Label>
                                <asp:Label ID="lblcomodityid" CssClass="normalTextSmaller" runat="server" Visible="False"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.comodityid")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn HeaderText="Swap Amt">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblSwpAmt" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.swapamount")%>'>
                                </asp:Label>
                                <%--<asp:Label ID="lblSwpAmt" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.swapamount")%>'>
                                </asp:Label>--%>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Repl Amt" Visible="true">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblRepAmt" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.repleamount")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="P.Value">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblpvalue" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.parcelvalue")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Atm Amt" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Right" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblLiabAmt" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.atmamount")%>'>
                                </asp:Label>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        
                        <asp:TemplateColumn HeaderText="Status" Visible="true">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lblstatusname" CssClass="normalTextSmaller" runat="server" Text='<%# DataBinder.Eval(Container, "DataItem.statusname")%>'>
                                </asp:Label>
                                <asp:Label ID="lblstatusid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.statusid")%>'>
                                </asp:Label>
                                <asp:Label ID="lblqty" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.quantity")%>'>
                                </asp:Label>
                                <asp:Label ID="lblgroupid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.servicegroupid")%>'>
                                </asp:Label>
                                <asp:Label ID="lbldailyrunatmid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.dailyrunatmid")%>'>
                                </asp:Label>
                                <asp:Label ID="lbloprresult" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.oprresult")%>'>
                                </asp:Label>
                                <asp:Label ID="lblstoptypeid" Visible="False" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.stoptypeid")%>'>
                                </asp:Label>
                                <asp:Label Visible="False" ID="lblpaymentmodeid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "paymentmodeid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblvendorid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "vendorid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblcouponno" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "couponno")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblfueltypeid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fueltypeid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblfuelsubtypeid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fuelsubtypeid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblfuelunitid" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fuelunitid")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblfuelrate" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "fuelrate")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblparcelvalue" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "parcelvalue")%>'
                                    runat="server" />
                                 <asp:Label Visible="False" ID="lbliscbrrequ" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "iscbrrequired")%>'
                                    runat="server" />
                                <asp:Label Visible="False" ID="lblremarks" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "remarks")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Counted" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:CheckBox ID="cbcounted" runat="server" Enabled="False" Checked='<%# DataBinder.Eval(Container, "DataItem.iscounted")%>'
                                    CssClass="fr2"></asp:CheckBox>
                            </ItemTemplate>
                        </asp:TemplateColumn>
                        <asp:TemplateColumn HeaderText="Operator" Visible="false">
                            <HeaderStyle HorizontalAlign="Center" CssClass="grid-header" VerticalAlign="Middle">
                            </HeaderStyle>
                            <ItemStyle HorizontalAlign="Center" CssClass="grid-edit-column" VerticalAlign="Top">
                            </ItemStyle>
                            <ItemTemplate>
                                <asp:Label ID="lbloperator" Visible="true" CssClass="normalTextSmaller" runat="server"
                                    Text='<%# DataBinder.Eval(Container, "DataItem.operator")%>'>
                                </asp:Label>
                                <asp:Label ID="lblatmstop" Visible="False" CssClass="normalTextSmaller" Text='&nbsp;<%# DataBinder.Eval(Container.DataItem, "StopAtm")%>'
                                    runat="server" />
                            </ItemTemplate>
                        </asp:TemplateColumn>
                    </Columns>
                </asp:DataGrid>
            </td>
        </tr>
        <tr>
            <td align="center">
                <input onclick="cancelme('rslist.aspx')" type="button" value="Cancel">
            </td>
        </tr>
        <tr>
            <td height="5">
            </td>
        </tr>
        <tr>
            <td style="width: 567px" valign="top" colspan="3">
                <span cssclass="normaltextsmaller"><font color="red" />*Records in red indicate that
                    it is a handed over ATM</span>&nbsp;
            </td>
        </tr>
        </tr>
    </table>
</asp:Content>
