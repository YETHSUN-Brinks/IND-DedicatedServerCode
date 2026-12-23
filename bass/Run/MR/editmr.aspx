<%@ Page Language="vb" AutoEventWireup="false" Inherits="BASS.editmr" CodeFile="editmr.aspx.vb"  MasterPageFile="~/MPBASSMain.master" %>
<asp:Content ContentPlaceHolderID=CPH1 runat=server  ID="c1">
    <img alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
        border="0"><font face="arial" size="1">&nbsp;<a href="../../default.aspx" title="Home">Home</a></font>&nbsp;<img
            alt="" hspace="0" src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif"
            border="0"><font face="arial" size="1">&nbsp;E-Masters<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp;Master Run<img alt="" hspace="0"
                src="<%=Application("APPLICATION_PATH")%>/images/arrow1.gif" border="0">&nbsp; Edit Master Run Creation</font> 
</asp:Content>
<asp:Content ContentPlaceHolderID="CPH2" runat="server" ID="Content1">
    <script language =javascript >
</script>
    <table class="tan-border" cellspacing="1" cellpadding="1" width="100%" border="0">
        <tr>
            <td class="tableHeaderText" align="left" bgcolor="#117fc0" colspan="2">
                <asp:Label ID="lbltitle" runat="server"></asp:Label></td>
        </tr>
        <tr>
            <td valign="top" align="left">
                <span class="normalTextSmallerBold">Branch <font color="red"><b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlbranch" runat="server" DataTextField="branchname" AutoPostBack="True"
                    DataValueField="branchid" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/branch/editbranch.aspx?flg=3&amp;su=')">
                    <img alt="Add New Branch" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rngddlbranch" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select branch " ControlToValidate="ddlbranch"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Shift <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlshift" onblur="getrunno" runat="server" DataTextField="shiftname"
                    AutoPostBack="True" DataValueField="shiftno" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/shift/editshift.aspx?flg=3&amp;su=')">
                    <img alt="Add New Shift" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Shift " ControlToValidate="ddlshift"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Day of Week<font color="red"> <b>*</b></font></span></td>
            <td valign="top">
                <asp:DropDownList ID="ddlday" runat="server" CssClass="fr2" AutoPostBack="True">
                    <asp:ListItem Value="0">--Select--</asp:ListItem>
                    <asp:ListItem Value="1">MON</asp:ListItem>
                    <asp:ListItem Value="2">TUE</asp:ListItem>
                    <asp:ListItem Value="3">WED</asp:ListItem>
                    <asp:ListItem Value="4">THR</asp:ListItem>
                    <asp:ListItem Value="5">FRI</asp:ListItem>
                    <asp:ListItem Value="6">SAT</asp:ListItem>
                    <asp:ListItem Value="7">SUN</asp:ListItem>
                </asp:DropDownList>&nbsp;
                <asp:RangeValidator ID="Rangevalidator2" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Day" ControlToValidate="ddlday"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
            
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Route No <font color="red"><b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlroute" runat="server" DataTextField="routeno" DataValueField="routeid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/broute/editbranchroute.aspx?flg=3&amp;su=')">
                    <img alt="Add New Route" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator3" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Route" ControlToValidate="ddlroute"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
         <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Run Type <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddlruntype" runat="server" AutoPostBack="true" DataTextField="remarks" DataValueField="runtypeid"   CssClass="fr2" OnSelectedIndexChanged="ddlruntype_OnSelectedIndexChanged">
               
                </asp:DropDownList>
               
                <asp:RangeValidator ID="Rangevalidatorruntype" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Run Type" ControlToValidate="ddlruntype"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
            </td>
        </tr>
         <tr id="rowHatchHide" runat="server">
                    <td valign="top" align="left" width="25%">
                        <span class="normalTextSmallerBold">FLM Route Type <font color="red"><b>*</b></font>
                        </span>
                    </td>
                    <td valign="top" bgcolor="#eeeeee">
                     <asp:RadioButton ID="rdbtnTophatch1" Text="Top Hatch" runat="server" GroupName="rdhatch" Checked="true" AutoPostBack="true"
                            CssClass="normalTextSmallerBold" />
                        <asp:RadioButton ID="rdbtnBottomhatch2" Text="Bottom Hatch" runat="server" GroupName="rdhatch" AutoPostBack="true"
                            CssClass="normalTextSmallerBold" />
                             <asp:RadioButton ID="rdbtnBothhatch" Text="Both" runat="server" GroupName="rdhatch" AutoPostBack="true"
                            CssClass="normalTextSmallerBold" />                          
                    </td>
         </tr>
        <tr>
        <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Is this dedicated Van route <asp:Label ID="Label1" Text="*" ForeColor="red" runat="server"></asp:Label></span></td>
         <td valign="top"  >
         <asp:RadioButtonList ID="RadioBtnlistdcv" runat="server" AutoPostBack="true" RepeatDirection="Horizontal" CssClass="normalTextSmaller"><asp:ListItem Text="Yes" Value="1"/> <asp:ListItem Text="No"  Value="2"/> </asp:RadioButtonList>
         </td>
        </tr>


    <tr id="citRouteRow" runat="server" style="display: none;">
          <td valign="top" align="left" width="25%">
              <span class="normalTextSmallerBold">Is CIT Route <asp:Label ID="Label2" Text="*" ForeColor="red" runat="server"></asp:Label></span>
          </td>
          <td valign="top">
              <asp:CheckBox ID="CITRouteCheckbox" runat="server" OnCheckedChanged="CITRouteCheckbox_CheckedChanged" AutoPostBack="true" />
          </td>
    </tr>

    <tr id="HolidayRunRow" runat="server" style="display:none;">
        <td valign="top" align="left" width="25%">
            <span class="normalTextSmallerBold">Is Holiday Run  <asp:Label ID="Label3" Text="*" ForeColor="red" runat="server"></asp:Label></span>
        </td>
        <td valign="top">
            <asp:CheckBox ID="HolidayRunCheckbox" runat="server"  AutoPostBack="false" />
        </td>
  </tr>





        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Master Run No<font color="red"> <b>*</b></font></span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtrunno" runat="server" CssClass="fr2" Enabled="False" MaxLength="50"></asp:TextBox><span
                    class="normalTextSmallerBold"><font color="red">Day No/Route/Shift</font> </span>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Time Zone <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:DropDownList ID="ddltimezone" runat="server" DataTextField="timezone" DataValueField="timezoneid"
                    CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/general/timezone/edittimezone.aspx?flg=3&amp;su=')">
                    <img alt="Add New Timezone" src="../../images/new.gif" border="0"></a>
                <asp:RangeValidator ID="Rangevalidator4" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please select Timezone" ControlToValidate="ddltimezone"
                    Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Start Time<font color="red"> <b>*</b></font> </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtstarttime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="starttimerefv" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Start Time" ControlToValidate="txtstarttime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="rxv" ControlToValidate="txtstarttime" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please Enter Proper Time" ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])"
                    runat="server"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Stop Time <font color="red"><b>*</b></font></span></td>
            <td valign="top" >
                <asp:TextBox ID="txtstoptime" runat="server" CssClass="fr2" MaxLength="50"></asp:TextBox>
                <asp:RequiredFieldValidator ID="Requiredfieldvalidator1" runat="server" CssClass="normalTextSmaller"
                    Display="Dynamic" ErrorMessage="Please enter Stop Time" ControlToValidate="txtstoptime"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="Regularexpressionvalidator1" ControlToValidate="txtstoptime"
                    CssClass="normalTextSmaller" Display="Dynamic" ErrorMessage="Please Enter Proper Time"
                    ValidationExpression="([01]?[0-9]|[2][0-3])(:[0-5][0-9])" runat="server"></asp:RegularExpressionValidator></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Escalation Group <font color="red"><b></b></font>
                </span>
            </td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:DropDownList ID="ddlescalationgroup" runat="server" DataTextField="escalationno"
                    DataValueField="escalationid" CssClass="fr2">
                </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bescalationgrp/editescalationgroup.aspx?flg=3&amp;su=')">
                    <img alt="Add New Escalation Group" src="../../images/new.gif" border="0"></a>
            </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Vehicle <font color="red"><b></b></font></span>
            </td>
            <td valign="top" >
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlvehiclebranch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlvehicle" Width="150px" CausesValidation="false" runat="server" CssClass="fr2"
                                DataTextField="vehicleno" DataValueField="branchvehicleid" AutoPostBack="true">
                            </asp:DropDownList>
                            &nbsp; <a href="javascript:GetUrl('../../management/branch/vehicle/editvehicle.aspx?flg=3&amp;su=')">
                                <img alt="Add New vehicle" src="../../images/new.gif" border="0"></a> &nbsp;&nbsp;&nbsp;
                            
                        </td>
                    </tr>
                </table>
            </td>
        
        </tr>
        <tr id ="tratmoff1" runat="server">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Officer 1
                    
                    <asp:Label ID="lblAtmo1Star" Text="*" ForeColor="red" runat="server"></asp:Label>
                </span>

            </td>
                 <td style="height: 20px" valign="top" bgcolor="#eeeeee" >
               
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr >
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo1branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlatmoff1" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                             <asp:RangeValidator ID="Rangevalidator7" runat="server" CssClass="normalTextSmaller"
                              Display="Dynamic" ErrorMessage="Please select Atm Officer 1" ControlToValidate="ddlatmoff1"
                              Type="integer" MaximumValue="999999" MinimumValue="1"></asp:RangeValidator>
                            <asp:Label ID="lblvalidateatm" runat="server" Font-Size="Smaller"></asp:Label>
                        </td>
                    </tr>
                </table>
                
         
            </td>          
        </tr>
        <tr id ="tratmoff2" runat="server">
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Atm Officer 2 <font color="red"><b></b></font></span>
            </td>
            <td style="height: 20px" valign="top">
              
                <table width="100%" cellpadding="0" border="0" cellspacing="0">
                    <tr>
                        <td width="25%">
                            <asp:DropDownList ID="ddlatmo2branch" AutoPostBack="true" Width="150px" runat="server"
                                CssClass="fr2" DataTextField="branchname" DataValueField="branchid">
                            </asp:DropDownList>
                        </td>
                        <td width="75%">
                            <asp:DropDownList ID="ddlatmoff2" runat="server" CssClass="fr2" DataTextField="fname"
                                DataValueField="employeeid" AutoPostBack="True">
                            </asp:DropDownList>&nbsp; <a href="javascript:GetUrl('../../management/branch/bemp/editbranchemployees.aspx?flg=3&amp;su=')">
                    <img alt="Add New Atm Officer" src="../../images/new.gif" border="0"></a>
                             <asp:CompareValidator EnableClientScript="true" CssClass="normalTextSmaller" runat="server" Type="Integer" Operator="NotEqual"
                                 ID="cvatmoff"   ControlToValidate="ddlatmoff2" ControlToCompare="ddlatmoff1"
                               Display="Dynamic" ErrorMessage="Atm Officer1 & Atm Officer2 cannot be same.">
                             </asp:CompareValidator>
                        </td>
                    </tr>
                </table>
              </td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerBold">Remarks</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtremarks" runat="server" CssClass="fr2" MaxLength="250" TextMode="MultiLine"
                    Rows="4" Width="320"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedby" runat="server">Modified By</asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top">
                <asp:TextBox ID="txtmodifiedby" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
        </tr>
        <tr>
            <td valign="top" align="left" width="25%">
                <span class="normalTextSmallerbold">
                    <asp:Label ID="lblmodifiedon" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
            <td valign="top" bgcolor="#eeeeee">
                <asp:TextBox ID="txtmodifiedon" runat="server" CssClass="fr2" Enabled="False" MaxLength="40"></asp:TextBox></td>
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
                    <asp:Label ID="lblErrMsgVendor" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Vendor Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td colspan="2">
                <font color="red">
                    <asp:Label ID="lblErrMsgProduct" runat="server" CssClass="normalTextSmaller" Visible="False"
                        Text="Please select Product Name"></asp:Label></font></td>
        </tr>
        <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr>
                        <td width="20%">
                        </td>
                        <td valign="top" align="left" width="10%">
                            <input id="lbsubmit" accesskey="S" type="submit" value="Submit" name="lbsubmit" runat="server">
                        </td>
                        <td valign="top" align="left" width="20%">
                            <input id="lbSave" accesskey="E" type="button" value="Submit &amp; Exit" name="lbSave"
                                runat="server">
                        </td>
                        <td valign="top" align="left" width="20%">
                            <asp:Button ID="Submit3" runat="server"  Visible='<%# Session("IsAddStopAllowed")%>' Text='Submit &amp; Assign Stop by Route'></asp:Button>
                            
                        </td>
                        <td valign="top" align="left" width="30%">
                            <input id="btnclose" accesskey="C" type="button" onclick="cancelme('mr.aspx')" value="Cancel" runat="server">
                            
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
         <tr>
            <td width="100%" colspan="2">
                <table cellspacing="2" cellpadding="2" width="100%" border="0">
                    <tr>
                         <td width="20%">
                        </td>
                        <td valign="top" align="left" width="35%">
                            <asp:Button ID="btnadhoatm" Text='Submit &amp; Assign AdHoc Atm' Visible='<%# Session("IsAddAdhocATMAllowed")%>' AccessKey="O" runat="server"></asp:Button>
                        </td>
                        <td valign="top" align="left" width="35%">
                            <asp:Button ID="Submit1" Visible='<%# Session("IsAddAtmAllowed")%>' Text='Submit &amp; Assign Atm by Route' runat="server"></asp:Button>
                        </td>
                        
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
                <span class="normalTextSmaller"><font color="red"><b>*</b></font> are required fields</span>&nbsp;
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <span class="normalTextSmaller"><font color="red"><b>*</b></font>Submit: <b>ALT+S ;</b></span>&nbsp;<span
                    class="normalTextsmaller">Submit And Exit: <b>ALT+E</b></span>&nbsp;<span class="normalTextsmaller">Add
                        Atm : <b>ALT+A</b></span>&nbsp;&nbsp;<span class="normalTextsmaller">Add Adhoc
                        Atm : <b>ALT+O</b></span>&nbsp;<span class="normalTextsmaller">Add STop : <b>ALT+T</b></span>&nbsp;<span
                            class="normalTextsmaller">Cancel : <b>ALT+C</b></span></td>
        </tr>
    </table>
</asp:Content>
