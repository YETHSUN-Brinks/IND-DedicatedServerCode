<%@ Control Language="C#" AutoEventWireup="true" CodeFile="HeaderDetails.ascx.cs" Inherits="UserControls_HeaderDetails" %>
<%--<script src="../jquery/jquery-1.8.0.min.js" type="text/javascript"></script>

<script src="../jquery/jquery-1.6.min.js" type="text/javascript"></script>

<script src="../jquery/jquery-1.7.1.min.js" type="text/javascript"></script>--%>
<script src="../Jquery/jquery-2.1.1.min.js" type="text/javascript"></script>

<%--<script src="../jquery/jquery-1.7.2.min.js" type="text/javascript"></script>
<script src="../Jquery/jquery-1.4.2.min.js" type="text/javascript"></script>--%>
     <script src="../Jquery/jquery-1.10.2.js" type="text/javascript"></script>

 <script src="../Jquery/jquery-ui.js" type="text/javascript"></script>   
    <link href="../Css/jquery-ui.css"  rel="stylesheet" type="text/css" /> 

<%--<script src="../Jquery/jquery-1.10.0.min.js" type="text/javascript"></script>
--%>
<link type="text/css" href="../Css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" />

<%--<link type="text/css" href="../Css/ui-lightness/blitzerjquery-ui.css" rel="stylesheet" />--%>
<script type="text/javascript" src="../jquery/jquery-1.7.2.min.js"></script>
<script type="text/javascript" src="../jquery/jquery-ui-1.8.19.custom.min.js"></script>
<script type="text/javascript" src ="../jquery/jquery.ui.timepicker.js"></script>


<script type ="text/javascript" >
    function CheckGridBurial()
    { }
    function CheckGridSelected()
    { }
    function CheckGridBurialSelected()
    { }

    function updateamt()
    { }
    function headerPageLoad() { 
   
      
    $(function () {
        SetDatePicker();
        var disabled = $('#txtArrivalTime').attr('disabled');
        if (disabled == true) {
            $("#txtArrivalTime").datepicker('disable');
        }
        else {
            $("#txtArrivalTime").datepicker('enable');
        }
    });


        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    SetDatePicker();

                }
            });
        };

        function SetDatePicker() {
            $("[id$=txtArrivalTime]").datepicker({
                dateFormat: "dd/mm/yy",
                showOn: "button",
                buttonImage: "../Images/calendar.png",
                buttonImageOnly: true

            });
        }
        $(function () {
            $('[id$=txtArrivalhoursecond]').timepicker(
                      

            ); //#<%=txtArrivalhoursecond.ClientID %>

            });
       
        $(function () {
            $('#<%=txtDepartureTime.ClientID %>').datepicker({
                dateFormat: "dd/mm/yy",
                showOn: "button",
                buttonImage: "../Images/calendar.png",
                buttonImageOnly: true

            });
        });
        $(function () {
            $('#<%= txtDeparturehoursecond.ClientID %>').timepicker();
        });

       
         
        $(function () {
            $('#<%=txtLibilityAmount.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //   $('#errmsg').html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtTotalAmt.ClientID %>').keypress(function (e) {
                if (e.which != 46 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //   $('#errmsg2').html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });
        });
        $(function () {
            $('#<%=txtKm.ClientID %>').keypress(function (e) {
                if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    //  $('#errmsg1').html("Digits Only").show().fadeOut("slow");
                    return false;
                }
            });
        });
        //txtArrivalhoursecond
        $(function () {
            $('[id$=txtArrivalhoursecond]').blur(function (e) {
                var value = $.trim($('[id$=txtArrivalhoursecond]').val()).split(':');
             //   alert(value[1]== "" );
                if (value[1] == "") {
                    $('[id$=txtArrivalhoursecond]').val($('[id$=txtArrivalhoursecond]').val() + "00");
                }
            });
        });
        $(function () {
            $('[id$=txtArrivalhoursecond]').keypress(function (e) {
                if (e.which != 58 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    return false;
                }
                else {

                    $('[id$=txtArrivalhoursecond]').keyup(function (e) {
                        // alert($.trim($('[id$=txtArrivalhoursecond]').val()).length);
                        if ($.trim($('[id$=txtArrivalhoursecond]').val()).length == 2) {
                            if (($.trim($('[id$=txtArrivalhoursecond]').val()) > 23)) {
                                alert("Please select Proper Hour");
                                $('[id$=txtArrivalhoursecond]').val("");
                            }
                            else {
                                if (e.which != 8) {
                                    var value = $('[id$=txtArrivalhoursecond]').val();
                                    $('[id$=txtArrivalhoursecond]').val(value + ":");
                                }
                            }

                        }
                        else if ($.trim($('[id$=txtArrivalhoursecond]').val()).length == 0 || $.trim($('[id$=txtArrivalhoursecond]').val()).length == 1) {
                            var value = $.trim($('[id$=txtArrivalhoursecond]').val()).indexOf(':');
                            //   alert(value);
                            if (value != -1) {
                                alert("Please Enter proper Time");
                                $('[id$=txtArrivalhoursecond]').val("");
                            }


                        }
                        else if ($.trim($('[id$=txtArrivalhoursecond]').val()).length > 2) {
                            var value = $.trim($('[id$=txtArrivalhoursecond]').val()).indexOf(':');
                            //  alert(value);
                            if (value != 2) {
                                alert("Please Enter proper Time");
                                $('[id$=txtArrivalhoursecond]').val("");
                            }
                            else {

                                var value = $.trim($('[id$=txtArrivalhoursecond]').val()).lastIndexOf(':');
                                if (value == 2) {
                                    var splitter = $.trim($('[id$=txtArrivalhoursecond]').val()).split(':');
                                    //alert(e.which);
                                 
                                    if (splitter[1] > 59) {
                                        alert("Please Enter proper Time");
                                        $('[id$=txtArrivalhoursecond]').val("");
                                    }
                                }
                                else {
                                    alert("Please Enter proper Time");
                                    $('[id$=txtArrivalhoursecond]').val("");
                                }
                            }


                        }
                    });
                }
            });
        });


        $(function () {
            $('[id$=txtDeparturehoursecond]').blur(function (e) {
                var value = $.trim($('[id$=txtDeparturehoursecond]').val()).split(':');
                //   alert(value[1]== "" );
                if (value[1] == "") {
                    $('[id$=txtDeparturehoursecond]').val($('[id$=txtDeparturehoursecond]').val() + "00");
                }
            });
        });
        $(function () {
            $('[id$=txtDeparturehoursecond]').keypress(function (e) {
                if (e.which != 58 && e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                    return false;
                }
                else {

                    $('[id$=txtDeparturehoursecond]').keyup(function (e) {
                        // alert($.trim($('[id$=txtArrivalhoursecond]').val()).length);
                        if ($.trim($('[id$=txtDeparturehoursecond]').val()).length == 2) {
                            if (($.trim($('[id$=txtDeparturehoursecond]').val()) > 23)) {
                                alert("Please select Proper Hour");
                                $('[id$=txtDeparturehoursecond]').val("");
                            }
                            else {
                                if (e.which != 8) {
                                    var value = $('[id$=txtDeparturehoursecond]').val();
                                    $('[id$=txtDeparturehoursecond]').val(value + ":");
                                }
                            }

                        }
                        else if ($.trim($('[id$=txtDeparturehoursecond]').val()).length == 0 || $.trim($('[id$=txtArrivalhoursecond]').val()).length == 1) {
                            var value = $.trim($('[id$=txtDeparturehoursecond]').val()).indexOf(':');
                            //   alert(value);
                            if (value != -1) {
                                alert("Please Enter proper Time");
                                $('[id$=txtDeparturehoursecond]').val("");
                            }


                        }
                        else if ($.trim($('[id$=txtDeparturehoursecond]').val()).length > 2) {
                            var value = $.trim($('[id$=txtDeparturehoursecond]').val()).indexOf(':');
                            //  alert(value);
                            if (value != 2) {
                                alert("Please Enter proper Time");
                                $('[id$=txtDeparturehoursecond]').val("");
                            }
                            else {

                                var value = $.trim($('[id$=txtDeparturehoursecond]').val()).lastIndexOf(':');
                                if (value == 2) {
                                    var splitter = $.trim($('[id$=txtDeparturehoursecond]').val()).split(':');
                                    //alert(splitter[1]);
                                    if (splitter[1] > 59) {
                                        alert("Please Enter proper Time");
                                        $('[id$=txtDeparturehoursecond]').val("");
                                    }
                                }
                                else {
                                    alert("Please Enter proper Time");
                                    $('[id$=txtDeparturehoursecond]').val("");
                                }
                            }


                        }
                    });
                }
            });
        });

       
   }
</script>
 <style type="text/css">
           .ModalPopupBG
        {
            background-color: rgb(253, 253, 253);
            filter: alpha(opacity=90);
            opacity: 0.8;
            
        }
        .Popupindent
        {
            background-color: #ddd;
            margin: 0px auto;
            width: 420px;
            position: relative;
            border: Gray 2px inset;
        }

.ui-datepicker { font-size:8pt !important}
 .err{ color:red;}
     .style1
     {
         width: 10%;
     }
     .style2
     {
         height: 24px;
     }
     .style4
     {
         width: 112px;
     }
     .style5
     {
         width: 72px;
     }
 </style>

<table width = "100%" border="0" >
<tr align ="left"   style="background:#E3F9F9 ;height:20px">
<td valign="bottom"  colspan ="2">Arrival Date:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Time:</td>
<td valign="bottom"  colspan ="2">Departue Date:&nbsp; Time:</td>
<td valign="bottom" >Km:</td>
<td valign="bottom" >ServiceType :</td>
<td valign="bottom" >Liability Amt:</td>
<td valign="bottom" >Total Amt :</td>
<td></td>
</tr >

<tr align="left"   style="background:#E3F9F9;height:20px" >
<td valign="top"  colspan ="2" width ="17%" >
    
    <asp:TextBox ID="txtArrivalTime" runat="server" TabIndex="15" Width="85px"></asp:TextBox> 
    <asp:TextBox ID="txtArrivalhoursecond" MaxLength="5" TabIndex="16" runat="server" Width="46px"></asp:TextBox> </td>
<td valign="top" colspan ="2"  width ="17%">
    <asp:TextBox ID="txtDepartureTime" Width="85px" TabIndex="17" runat="server"></asp:TextBox>
     <asp:TextBox ID="txtDeparturehoursecond" MaxLength="5" TabIndex="18" runat="server" Width="46px"></asp:TextBox>
    </td>
<td valign="top"  width ="8%">
    <asp:TextBox ID="txtKm" runat="server" TabIndex="19" Width="70px"></asp:TextBox><%-- <span id="errmsg1" class ="err" ></span>--%></td>
<td valign="top"  width ="16%">
    <asp:DropDownList ID="ddlServiceType_Header" runat="server" TabIndex="20" Height="22px" Width="169px">
    <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
    </asp:DropDownList>
</td>
<td valign="top"  width ="11%">
    <asp:TextBox ID="txtLibilityAmount" runat="server" TabIndex="21" Width="100px"></asp:TextBox><%--<span id="errmsg" class ="err"></span>--%></td>
<td valign="top" width ="11%">
    <asp:TextBox ID="txtTotalAmt" runat="server" TabIndex="22" Width="100px"></asp:TextBox><%--<span id="errmsg2" class ="err"></span>--%> </td>
    <td valign="top" width ="10%" >
       <%-- <input id="BtnViewHeaderDetails" type="button" onclick="Show()"  value="View Header Details" />--%>
        <asp:Button ID="BtnViewHeaderDetails" TabIndex="23" runat="server" 
            Text="View Header Details" onclick="BtnViewHeaderDetails_Click" />
       </td>
         

</tr>
</table>
<asp:HiddenField ID="hdnHeadervalidate" runat="server" />
    <ajaxToolkit:ModalPopupExtender ID="Headermessgebox" runat="server" BackgroundCssClass="ModalPopupBG"
        TargetControlID="hdnHeadervalidate"    PopupControlID="dialog" CancelControlID="btnCancel" >
    </ajaxToolkit:ModalPopupExtender>
      
      <asp:Panel ID="dialog" Style="display: none;" runat="server">

 <div  >   
                 <%--   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                         <ContentTemplate>--%>
              <table cellspacing="0" cellpadding="0" border="0" class="tan-border" style="border: Solid 3px #8caee1;
                                width: 600px; height: 70%">
                                <tr style="background-color: #8caee1; ">
                                    <td colspan="5" style=" height: 10%; color: White; font-weight: bold;
                                        font-size: larger" align="left">
                                        Route Header Information
                                    </td>
                                    <td align="right"  >
                                        <asp:ImageButton ID="ImgCancelBtn"  ImageUrl="~/Images/close.gif" OnClick="ImgCancelBtn_Click" ToolTip="Close"  runat="server" /> 
                                    </td>
                                </tr>
                                <tr >
                                    <td valign="middle" class="style1" >
                                        <asp:Label ID="Label3"  Font-Size ="Smaller" runat="server" Text="Route No:"></asp:Label> 
                                    </td>
                                    <td width ="100px" >
                                        <asp:TextBox ID="txtRouteNo" Font-Size="Smaller" 
                                         ReadOnly="true" BackColor="#E3F9F9"   BorderWidth="0px" 
                                            runat="server" Width="90px"></asp:TextBox>
                                    </td>
                                     <td  valign="middle" class="style2"  >
                                       <asp:Label ID="Label4"  Font-Size ="Smaller" runat="server" 
                                             Text="Run Date:"></asp:Label> 
                                    </td>
                                    <td class="style4"  >
                                       <asp:TextBox ID="txtRunDate" Font-Size="Smaller" ReadOnly="true" BackColor="#E3F9F9" Width="100px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td valign="middle" class="style5">
                                       <asp:Label ID="Label1" Font-Size ="Smaller" runat="server" Text="Vehicle No:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtVehicleNo" Font-Size="Smaller" ReadOnly="true" BackColor="#E3F9F9" Width="179px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                 <tr >
                                    <td valign="middle" class="style1" >
                                        <asp:Label ID="Label2" Font-Size ="Smaller" runat="server" Text="Crew 1:"></asp:Label> 
                                    </td>
                                    <td  >
                                        <asp:TextBox ID="txtCrew1" Font-Size="Smaller" ReadOnly="true" BackColor="#E3F9F9" Width="90px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td  valign="middle" class="style2" >
                                       <asp:Label ID="Label5" Font-Size ="Smaller" runat="server" Text="Cell No:"></asp:Label> 
                                    </td>
                                    <td class="style4"  >
                                       <asp:TextBox ID="txtCellno" Font-Size="Smaller" BackColor="#E3F9F9" ReadOnly="true" Width="100px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td valign="middle" class="style5" >
                                       <asp:Label ID="Label6" Font-Size ="Smaller" runat="server" Text="Driver:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtDriver" Font-Size="Smaller" ReadOnly="true" BackColor="#E3F9F9" Width="179px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                 <tr>
                                    <td valign="middle" class="style1" >
                                        <asp:Label ID="Label7" Font-Size ="Smaller" runat="server" Text="Crew 2:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtCrew2" Font-Size="Smaller" ReadOnly="true" BackColor="#E3F9F9" Width="90px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td  valign="middle" class="style2"  >
                                       <asp:Label ID="Label8" Font-Size ="Smaller" runat="server" Text="Cell No:"></asp:Label> 
                                    </td>
                                    <td class="style4"  >
                                       <asp:TextBox ID="txtCellNo2" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9" Width="100px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td valign="middle" class="style5">
                                       <asp:Label ID="Label9" Font-Size ="Smaller" runat="server" Text="Km Out :"></asp:Label> 
                                    </td>
                                    <td  >
                                        <asp:TextBox ID="txtKmout" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9" Width="179px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                </tr>
                                 <tr>
                                    <td valign="middle" class="style1" >
                                        <asp:Label ID="Label10" Font-Size ="Smaller" runat="server" Text="Gunman 1:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtGunman1" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9" Width="90px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td  valign="middle" class="style2" >
                                       <asp:Label ID="Label11" Font-Size ="Smaller" runat="server" Text="Loader 1:"></asp:Label> 
                                    </td>
                                    <td class="style4"  >
                                       <asp:TextBox ID="txtldr1" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9"  Width="100px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td valign="middle" class="style5">
                                       <asp:Label ID="Label12" Font-Size ="Smaller" runat="server" Text="Start Date Time:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtStrtdatetime" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9"   BorderWidth="0px" 
                                            runat="server" Width="179px"></asp:TextBox>
                                    </td>
                                </tr>
                                 <tr>
                                    <td valign="middle" class="style1" >
                                        <asp:Label ID="Label13" Font-Size ="Smaller" runat="server" Text="Gunman 2:"></asp:Label> 
                                    </td>
                                    <td >
                                        <asp:TextBox ID="txtgunman2" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9" Width="90px"  BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     <td  valign="middle" class="style2"  >
                                       <asp:Label ID="Label14" Font-Size ="Smaller" runat="server" Text="Loader 2:"></asp:Label> 
                                    </td>
                                    <td colspan="3" >
                                       <asp:TextBox ID="txtldr2" ReadOnly="true" Font-Size="Smaller" BackColor="#E3F9F9"  Width="100px"   BorderWidth="0px" runat="server"></asp:TextBox>
                                    </td>
                                     
                                </tr>
                           
                                <tr>
                                    <td align="center" colspan="6" class="style1">
                                        
                                        <asp:Button ID="btnCancel" runat="server" style="width: 60" Text="Cancel" 
                                            onclick="btnCancel_Click" />
                                        <%--<input id="btnCancel" type="button" style="width: 60" onclick="Reset()" value="Cancel" />--%>
                                    </td>
                                </tr>
                             
                            </table>
  <%--     </ContentTemplate>
<Triggers>
<asp:AsyncPostBackTrigger ControlID ="BtnViewHeaderDetails" EventName="Click" />
<asp:PostBackTrigger ControlID ="ImgCancelBtn"  /> 
</Triggers>
</asp:UpdatePanel>--%>
       </div> 
        </asp:Panel>
 
 