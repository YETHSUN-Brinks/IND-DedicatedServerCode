<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ResendOTP.aspx.cs" Inherits="management_cit_StopClientCodeMobileOTP_ResendOTP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Resend Mobile OTP</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link href="css/bootstrap.css" rel="stylesheet" />
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.11.3.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
    <link href="css/style.css" rel="stylesheet" />
    <link href="https://cdn.jsdelivr.net/lightgallery/1.3.9/css/lightgallery.min.css" rel="stylesheet" />
    <script src="js/resendClientOTP.js" type="text/javascript"></script>
    <%--<script type="text/javascript" src="js/resendOTP.js"></script>--%>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <style type="text/css">
        ul.gallery {
            margin-left: 3vw;
            margin-right: 3vw;
        }

        .zoom {
            -webkit-transition: all 0.35s ease-in-out;
            -moz-transition: all 0.35s ease-in-out;
            transition: all 0.35s ease-in-out;
            cursor: -webkit-zoom-in;
            cursor: -moz-zoom-in;
            cursor: zoom-in;
        }

        /*capture time
deposite slip amount*/

        .img-thumbnail .product-overlay {
            width: 90%;
            height: 90%;
            position: absolute;
            padding: 20px;
            background: rgba(0, 0, 0, 0.7);
            color: #fff;
            top: 5%;
            left: -100%;
            transition-duration: 0.4s;
            -webkit-transition: left 0.5s ease-in-out;
        }

        .zoom:hover,
        .zoom:active,
        .zoom:focus {
            -ms-transform: scale(1.2);
            -moz-transform: scale(1.5);
            -webkit-transform: scale(1.5);
            -o-transform: scale(1.5);
            transform: scale(1.5);
            position: relative;
            z-index: 100;
        }

        @media only screen and (max-width: 768px) {
            ul.gallery {
                margin-left: 15vw;
                margin-right: 15vw;
            }
        }

        .img-thumbnail {
            display: inline-block;
            height: 100px;
            width: 100px;
            padding: 4px;
            line-height: 1.42857143;
            background-color: #fff;
            border: 1px solid #afadad;
            border-radius: 4px;
            -webkit-transition: all .2s ease-in-out;
            -o-transition: all .2s ease-in-out;
            transition: all .2s ease-in-out;
        }

        .imgthumbnail {
            display: inline-block;
            height: 400px;
            width: 400px;
            padding: 4px;
            line-height: 1.42857143;
            background-color: #fff;
            border: 1px solid #afadad;
            border-radius: 4px;
            -webkit-transition: all .2s ease-in-out;
            -o-transition: all .2s ease-in-out;
            transition: all .2s ease-in-out;
        }


        .TopHeader {
            background-image: url('image/top1bg.gif');
        }

        .card {
            margin-top: 10px;
        }

        .tableData {
            margin: -.5em 0 1em 1em !important;
        }

        .hdndisplay1 {
        }

        .modal-header {
            border-bottom: 0px;
        }

        ul.a {
            list-style-type: circle;
        }

        .pagination {
            display: -webkit-box;
            display: -ms-flexbox;
            padding-right: 0;
            list-style: none;
            border-radius: 0.25rem;
        }

        .card .card-block ul.pagination li {
            margin-right: 0;
        }

        page-link:not([disabled]):not(.disabled) {
            cursor: pointer;
        }

        .paginate_button > a.active {
            color: #fff;
            cursor: default;
            background-color: #337ab7;
            border-color: #337ab7;
        }

        .pagination > li > a, .pagination > li > span {
            position: relative;
            float: left;
            padding: 6px 12px;
            margin-left: -1px;
            line-height: 1.42857143;
            color: #337ab7;
            text-decoration: none;
            background-color: #fff;
            border: 1px solid #ddd;
        }

        .pagination > li > a {
            background: #fafafa;
            color: #666;
        }

        .btn-sm1 {
            padding: 4px 5px !important;
        }

        .pageIndex {
            padding: .3em;
        }

        .page-link {
            position: relative;
            display: block;
            padding: 0.3em 0.4em;
            font-weight: 600;
            line-height: 1.2;
            color: #3c8dbc;
            background-color: #fff;
            border: 1px solid #8a8a8a;
        }


        .imgMiddle {
            display: flex;
            align-items: center;
            margin-bottom: .7em;
            justify-content: center
        }

        .tblOtpData tr td {
            vertical-align: middle;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="TopHeader">
            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                <tbody>
                    <tr>
                        <td width="10%" valign="top">
                            <img id="ctl00_imglogo" src="../../../Images/logo.gif" style="border-width: 0px;">
                        </td>
                        <td width="100%">
                            <table cellspacing="0" cellpadding="0" border="0" width="100%">
                                <tbody>
                                    <tr>
                                        <td width="100%" align="center">
                                            <span id="ctl00_lblprjname"><font size="5" color="#ffffff" face="Impact">&nbsp;Brinks </font><font size="5" color="#ffffff" face="impact"><i>e</i></font>&nbsp;<font size="5" color="#ffffff" face="Impact">Routing</font>&nbsp;<font size="3" color="#ffffff" face="Impact">v</font>&nbsp;<font size="5" color="#ffffff" face="Impact">1.5</font>&nbsp;<font size="5" color="#ffffff" face="Impact">CSC Server</font></span>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="100%" valign="bottom">
                                            <table cellspacing="2" cellpadding="1" border="0" width="100%">
                                                <tbody>
                                                    <tr>
                                                        <td width="70%">&nbsp;
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../#" id="ctl00_athelp" title="Help">Help</a>
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../#" id="ctl00_atcontact" title="Contact">Contact</a>
                                                        </td>
                                                        <td>
                                                            <a class="LinkData" href="../../Logout.aspx" id="ctl00_atso" title="Sign out">Sign Out</a>
                                                        </td>
                                                        <td class="li">
                                                            <b>Login:<asp:Label runat="server" ID="lblusername"></asp:Label>
                                                            </b>
                                                        </td>
                                                    </tr>
                                                </tbody>
                                            </table>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                    </tr>
                </tbody>
            </table>
            <div class="content-header">
                <ol class="breadcrumb">
                    <li><a class="LinkData" href="../../../default.aspx" id="btnHome" title="Go to Home">Home <i class="fa fa-home"></i></a>&nbsp; &nbsp; <a href="#">Resend <b>Mobile OTP</b> &nbsp; <i class="fa fa-mobile"></i></a></li>
                </ol>
            </div>
        </div>
        <div class="container resendOTPs">
            <%--<img class="imgrotate" src="http://projectpuffin.audubon.org/sites/g/files/amh646/f/styles/hero_mobile/public/atpu-scholtz.jpg" />--%>

            <%--<div class="container">
                <div class="row">
                    <div class="col-md-4">
                        <div class="img5box">
                            <img class="img5" src="image/image1.jpg" alt="">
                            <div class="img5text">capture time <b>2021-03-01 17:39:36.000</b><br /> deposite slip amount - <b>20,000</b></div>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="cours2" style="overflow: hidden;">
                            <img class="hover" src="image/image1.jpg" style="width: 100%; border: 1px solid transparent; transition: 1s;" />

                            <div class="cours4 text-center">
                                <p style="text-align: center; color:#FFF">capture time <b>2021-03-01 17:39:36.000</b><br /> deposite slip amount - <b>20,000</b></p>
                            </div>

                        </div>
                    </div>
                </div>
            </div>--%>
            <div class="row NonRoute">

                <div class="col-sm-7">
                    <h3>Resend OTP </h3>
                </div>
                <div class="col-sm-5">
                    <a title="Filter Record" id="UWflip1" class="IconA bg-c-blue btn-primary btn-sm" href="#"><i class="fa fa-search"></i></a>
                </div>
                <div class="col-sm-12">
                    <div class="panelSearch" id="panelSearch1">
                        <div class="box box-primary boxprimary">
                            <div class="box-body">
                                <div class="row">
                                    <div class="col-sm-12 col-xl-2">
                                        <label>Branch</label>
                                        <select id="ddlBranch" class="form-control">
                                            <option value="">Select Branch</option>
                                        </select>
                                    </div>
                                    <div class="col-sm-12 col-xl-2">
                                        <label>Route</label>
                                        <select id="ddlRoute" class="form-control">
                                            <option value="">Select Route No</option>
                                        </select>
                                    </div>
                                    <div class="col-sm-12 col-xl-3">
                                        <div class="form-group">
                                            <label for="BusinessType">Billing Customer</label>
                                            <select id="ddlBilling" name="select" class="form-control form-control-inverse">
                                                <option value="">Select BIlling Customer</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="col-sm-12 col-xl-3">
                                        <div class="form-group">
                                            <label for="BusinessType">Service Customer</label>
                                            <select id="ddlService" name="select" class="form-control form-control-inverse">
                                                <option value="">Select Service Customer</option>
                                            </select>
                                        </div>
                                    </div>
                                    <div class="col-sm-12 col-xl-2">
                                        <div class="form-group">
                                            <label for="EndDate">Stop Name</label>
                                            <select id="ddlStop" name="select" class="form-control">
                                                <option value="">Select Stop</option>
                                            </select>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="box-footer">
                                <a class="btn btn-primary btn-sm pull-right" id="searchResendOTPData">Search</a>
                                <a class="btn btn-primary btn-sm pull-right" href="#" id="CloseSlideFlip">Close </a>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-12">
                    <h5><span style="font-size: 1.4em; color: #000">Run Date </span>&nbsp;<span class="badge badge-primary"><asp:Label runat="server" ID="lblCurrentDate"></asp:Label></span></h5>
                </div>
            </div>

            <div class="row">
            </div>

            <div class="card card-table">
                <div class="card-body table-responsive cardbody" id="topOTPList1">
                    <div class="tableHeight tableResponsive">
                        <table class="table table-bordered table-striped table-hover table-sticky">
                            <thead>
                                <tr>
                                    <th id="thOTPData1" class="thOTPData1">View</th>
                                    <th class="hdndisplay1">branchid</th>
                                    <th class="hdndisplay1">billtocustomerid</th>
                                    <th class="hdndisplay1">customerid</th>
                                    <th class="hdndisplay1">stopid</th>
                                    <th>Branch </th>
                                    <th>Route No.</th>
                                    <th>Billing Customer</th>
                                    <th>Service Customer</th>
                                    <th>Stop Name </th>
                                    <th>Stop Desc</th>
                                    <th>Client Code </th>
                                    <th class="hdndisplay1">stopClientCodeOTPid</th>
                                    <th class="hdndisplay1">OTP </th>
                                    <th>Pickup Type</th>
                                    <th>Pickup Amount</th>
                                    <th>No Pickup Reason</th>
                                    <th>Generated On</th>
                                    <th></th>
                                    <th class="hdndisplay1">dailyrunstopid</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyResndOTPHeader">
                                <tr>
                                    <td colspan="14" valign="bottom" style="text-align: center">No Record Found</td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>

        </div>

        <div class="sm-modal mdmodal md-effect-1" id="OTPDataView">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>View OTP Data</b> &nbsp;</span></h5>
                    <a class="close btnModelClose" id="CloseOTPDataView"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row">
                    <div class="col-sm-12">
                        <table class="table table-bordered table-striped table-sticky">
                            <thead>
                                <tr>
                                    <th>Branch</th>
                                    <th>Details</th>
                                </tr>
                            </thead>
                            <tbody id="tbodyOTPViewData">
                            </tbody>
                        </table>
                       <%-- <table class="table">
                            <thead>
                                <tr>

                                    <th>isAmountMatch</th>
                                    <th>Remarks</th>
                                    <th>Reason</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr>
                                    <th>
                                        <fieldset id="grpOTPAmountMatch">
                                            <input type="radio" value="1" name="groupAmountMatch">&nbsp;YES &nbsp;
                                    <input type="radio" value="0" name="groupAmountMatch">&nbsp;NO
                                        </fieldset>
                                    </th>
                                    <td>
                                        <input type="text" id="txtOtpRemarks" class="form-control" placeholder="Remarks" /></td>
                                    <td>
                                        <select id="ddlReasonOTP" name="select" class="form-control">
                                            <option value="0">Select Stop</option>
                                            <option value="1">Reason 1</option>
                                        </select></td>

                                </tr>
                            </tbody>
                        </table>
                        <a href="#" class="btn btn-primary btn-sm pull-left" onclick="GetDepositeOTP()">Get OTP</a> <span><b>OTP - </b><span class="badge badge-primary"><span id="lblOTPData"></span></span></span>--%>
                    </div>
                    <%--<div class="col-sm-6">

                        <table class="tblOtpData table table-bordered table-striped" id="tableOTPGallery">
                            <thead>
                                <tr>
                                    <th colspan="7">Total Amount - <i class='fa fa - inr'></i><span id="otpSlipTotalAmount"></span></th>
                                </tr>
                            </thead>
                            <tbody id="tbodyOTPDepositSlip">
                            </tbody>
                        </table>

                    </div>--%>
                </div>
            </div>
        </div>

        <div class="sm-modal mdmodal md-effect-1" id="DepositeSlipView">
            <div class="box md-content">
                <div class="modelHeader">
                    <h5><span><b>View Deposite Slip</b> &nbsp;</span></h5>
                    <a class="close btnModelClose" id="CloseDepSlip"><i class="fa-close fa"></i></a>
                </div>
                <div class="box-body row">
                     <p class="slipAmount" id="imageSlipAmount"></p>
                    <div class="col-sm-12 imgMiddle" id="depositeImage">
                    </div>
                    <div class="col-sm-12" style="display: flex">
                        <table class="slipAmount">
                                <tr>
                                    <td> <input onclick="rotateSlip()" class="btn btn-primary btn-sm btn-sm1" type="button" value="Image Rotate"></td>
                                    
                                </tr>
                            </table>
                    </div>
                </div>
            </div>
        </div>

        <div class="md-overlay"></div>
        <div class="StopLoaderGIF"></div>
        <input type="hidden" id="txtPagination" class="form-control" value="10" />
        <input type="hidden" id="idIsOTPViewAllowed" class="form-control" value="" />
        <input type="hidden" id="hdnDepositeSlipOTP" class="form-control" value="" />
        <input type="hidden" id="hdnstopClientCodeOTPid" class="form-control" value="" />
        <input type="hidden" id="hdnImageData" class="form-control" value="http://103.13.98.87/PDAPhoto/01-03-2021/27422136_WhitedepositeSlip_0_1614577213028_DSB.jpg" />
        <script type="text/javascript">
            $("a#UWflip1").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            $("a#CloseSlideFlip").click(function () {
                $("#panelSearch1").slideToggle("fast");
            });
            $('a#searchResendOTPData').click(function () {
                searchResendOTPData();
            });
            $('.img5box').hover(
                function () { $('.img5text').addClass('img5textHover') },
                function () { $('.img5text').removeClass('img5textHover') }
            )
            $("a#CloseOTPDataView").click(function () {
                $("#OTPDataView").removeClass("md-show");
            });

            $("a#CloseDepSlip").click(function () {
                $("#DepositeSlipView").removeClass("md-show");
                $("#OTPDataView").addClass("md-show");
            });
            function isNumber(current, evt) {
                var txt = String.fromCharCode(evt.which);
                if (!txt.match("[0-9.]")) {
                    return false;
                }
                if (($(current).val().indexOf('.') != -1) && ($(current).val().substring($(current).val().indexOf('.'), $(current).val().indexOf('.').length).length > 2)) {
                    if (evt.keyCode !== 8 && evt.keyCode !== 46) {
                        evt.preventDefault();
                    }
                }
            }


            //var degrees = 0;
            //$('.imgrotate1').click(function rotateMe(e) {
            //    debugger;
            //    degrees += 90;
            //    //$('.img').addClass('rotated'); // for one time rotation
            //    $('.imgrotate1').css({
            //        'transform': 'rotate(' + degrees + 'deg)',
            //        '-ms-transform': 'rotate(' + degrees + 'deg)',
            //        '-moz-transform': 'rotate(' + degrees + 'deg)',
            //        '-webkit-transform': 'rotate(' + degrees + 'deg)',
            //        '-o-transform': 'rotate(' + degrees + 'deg)'
            //    });
            //})

            function rotateSlip() {
                var angle = ($('#imgrotates').data('angle') + 90) || 90;
                $('#imgrotates').css({ 'transform': 'rotate(' + angle + 'deg)' });
                $('#imgrotates').data('angle', angle);
            }


        </script>
    </form>
</body>
</html>
