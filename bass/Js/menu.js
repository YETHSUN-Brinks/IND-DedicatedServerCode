	var NoOffFirstLineMenus=5;			// Number of first level items
	var LowBgColor='#eeeeee'//'#ffffff'//'#d4d0c8'//'#336666'; //'#3366CC';		// Background color when mouse is not over
	var LowSubBgColor='#eeeeee'//'#a5acb2'//'#eeeeee'//'#6F7A6C'//'#d4d0c8'//'#336666';//'#3366CC';			// Background color when mouse is not over on subs
	var HighBgColor='#8CAEE1'//'#330099'///'#a3c6c6';//'#7999ff';			// Background color when mouse is over
	var HighSubBgColor='#8CAEE1'//'#330099'//'#7ba2a5';//'#3399ff';			// Background color when mouse is over on subs
	var FontLowColor='#000000';			// Font color when mouse is not over
	var FontSubLowColor='black';			// Font color subs when mouse is not over
	var FontHighColor='#000000';			// Font color when mouse is over
	var FontSubHighColor='white';			// Font color subs when mouse is over
	var BorderColor='';			// Border color
	var BorderSubColor='#a5acb2'//'#000000';			// Border color for subs
	var BorderWidth=0;				// Border width
	var BorderBtwnElmnts=1;			// Border between elements 1 or 0
	var FontFamily="verdana,arial,Tahoma,comic sans ms,technical"	// Font family menu items
	var FontSize=10;				// Font size menu items
	var FontBold=1;				// Bold menu items 1 or 0
	var FontItalic=0;				// Italic menu items 1 or 0
	var MenuTextCentered='left';			// Item text position 'left', 'center' or 'right'
	var MenuCentered='left';			// Menu horizontal position 'left', 'center' or 'right'
	var MenuVerticalCentered='top';		// Menu vertical position 'top', 'middle','bottom' or static
	var ChildOverlap=.2;				// horizontal overlap child/ parent
	var ChildVerticalOverlap=.2;			// vertical overlap child/ parent
	var StartTop=90;				// Menu offset x coordinate
	var StartLeft=5;				// Menu offset y coordinate
	var VerCorrect=0;				// Multiple frames y correction
	var HorCorrect=0;				// Multiple frames x correction
	var LeftPaddng=0;				// Left padding
	var TopPaddng=0;				// Top padding
	var FirstLineHorizontal=0;			// SET TO 1 FOR HORIZONTAL MENU, 0 FOR VERTICAL
	var MenuFramesVertical=1;			// Frames in cols or rows 1 or 0
	var DissapearDelay=300;			// delay before menu folds in
	var TakeOverBgColor=1;			// Menu frame takes over background color subitem frame
	var FirstLineFrame='navig';			// Frame where first level appears
	var SecLineFrame='space';			// Frame where sub levels appear
	var DocTargetFrame='space';			// Frame where target documents appear
	var TargetLoc='';				// span id for relative positioning
	var HideTop=0;				// Hide first level when loading new document 1 or 0
	var MenuWrap=1;				// enables/ disables menu wrap 1 or 0
	var RightToLeft=0;				// enables/ disables right to left unfold 1 or 0
	var UnfoldsOnClick=0;			// Level 1 unfolds onclick/ onmouseover
	var WebMasterCheck=0;			// menu tree checking on or off 1 or 0
	var ShowArrow=1;				// Uses arrow gifs when 1
	var KeepHilite=1;				// Keep selected path highligthed
	var tri = url + "/images/tri.gif";
	var tridown = url +  "/images/trileft.gif";
	var trileft = url + "/images/trileft.gif";
	var Arrws=[ tri,5,10,tridown,10,5,trileft,5,10];	// Arrow source, width and height


function BeforeStart(){return}
function AfterBuild(){return}
function BeforeFirstOpen(){return}
function AfterCloseAll(){return}


// Menu tree
//	MenuX=new Array(Text to show, Link, background image (optional), number of sub elements, height, width);
//	For rollover images set "Text to show" to:  "rollover:Image1.jpg:Image2.jpg"

Menu1=new Array("<img src=" + url+ "/images/db.gif border=0>Management","","",12,20,140);
	Menu1_1=new Array("<img src=" + url+ "/images/db.gif border=0>ATM","","",15,20,140);
		Menu1_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>ATM",url+"/management/atm/atm/atm.aspx","",0,20,145);
		Menu1_1_2=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Model",url+"/management/atm/amodel/atmmodel.aspx","",0,20,145);
		Menu1_1_3=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Taken Over",url+"/management/atm/ato/atmtakenover.aspx","",0,20,145);
		Menu1_1_4=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Handed Over",url+"/management/atm/aho/atmhandedover.aspx","",0,20,145);
		Menu1_1_5=new Array("<img src=" + url+ "/images/db.gif border=0>ATM On Hold",url+"/management/atm/ahold/atmonhold.aspx","",0,20,145);
		Menu1_1_6=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Resume",url+"/management/atm/aresume/atmonresume.aspx","",0,20,145);
		Menu1_1_7=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Transfer",url+"/management/atm/atr/atmtransfer.aspx","",0,20,145);
		Menu1_1_8=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Replacement",url+"/management/atm/arepl/editatmreplacement.aspx","",0,20,145);
		Menu1_1_9=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Landmark",url+"/management/atm/aland/atmLandmark.aspx","",0,20,145);
		Menu1_1_10=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Location",url+"/management/atm/aloca/atmLocation.aspx","",0,20,145);
	    Menu1_1_11=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Entrance",url+"/management/atm/aentr/atmEntrance.aspx","",0,20,145);
	    Menu1_1_12=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Reason",url+"/management/atm/areason/atmReason.aspx","",0,20,145);
		Menu1_1_13=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Manufacturer",url+"/management/atm/amanuf/atmManufacturer.aspx","",0,20,145);	
		Menu1_1_14=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Machine Type",url+"/management/atm/amachine/atmMachineType.aspx","",0,20,145);	
		Menu1_1_15=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Model Series",url+"/management/atm/amsrs/atmMSeries.aspx","",0,20,145);	
		
		
	    	
	Menu1_2=new Array("<img src=" + url+ "/images/db.gif border=0>Branch","","",15,20,140);
		Menu1_2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Branch",url+"/management/branch/branch/branch.aspx","",0,20,150);
		Menu1_2_2=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Emp",url+"/management/branch/bemp/branchemployees.aspx","",0,20,150);
		Menu1_2_3=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Emp Detail",url+"/management/branch/bempdtl/branchemprsp.aspx","",0,20,150);
		Menu1_2_4=new Array("<img src=" + url+ "/images/db.gif border=0>Emp Cell",url+"/management/branch/bempcell/bempcell.aspx","",0,20,150);
		Menu1_2_5=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Customer",url+"/management/branch/bcust/branchcustomer.aspx","",0,20,145);
		Menu1_2_6=new Array("<img src=" + url+ "/images/db.gif border=0>Escalation",url+"/management/branch/bescalation/branchescalation.aspx","",0,20,145);
		Menu1_2_7=new Array("<img src=" + url+ "/images/db.gif border=0>Escalation Group",url+"/management/branch/bescalationgrp/escalationgroup.aspx","",0,20,145);
		Menu1_2_8=new Array("<img src=" + url+ "/images/db.gif border=0>Cellular",url+"/management/branch/cellular/cellularmaster.aspx","",0,20,145);
		Menu1_2_9=new Array("<img src=" + url+ "/images/db.gif border=0>Device",url+"/management/branch/device/device.aspx","",0,20,145);
		Menu1_2_10=new Array("<img src=" + url+ "/images/db.gif border=0>Device Type",url+"/management/branch/devicetype/devicetype.aspx","",0,20,145);
		Menu1_2_11=new Array("<img src=" + url+ "/images/db.gif border=0>Route",url+"/management/branch/route/route.aspx","",0,20,145);
		Menu1_2_12=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Route",url+"/management/branch/broute/branchroute.aspx","",0,20,145);
		Menu1_2_13=new Array("<img src=" + url+ "/images/db.gif border=0>Vehicle",url+"/management/branch/vehicle/vehicle.aspx","",0,20,145);
		Menu1_2_14=new Array("<img src=" + url+ "/images/db.gif border=0>Shift",url+"/management/branch/shift/shift.aspx","",0,20,145);
		Menu1_2_15=new Array("<img src=" + url+ "/images/db.gif border=0>Designation",url+"/management/branch/dsgn/dsgn.aspx","",0,20,145);
		
	Menu1_3=new Array("<img src=" + url+ "/images/db.gif border=0>Customer","","",2,20,165);
		Menu1_3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Customer",url+"/management/cust/cust/customer.aspx","",0,20,165);
		Menu1_3_2=new Array("<img src=" + url+ "/images/db.gif border=0>Customer.Resp.Zone ",url+"/management/cust/custrepzone/custresponsezone.aspx","",0,20,165);
		
	Menu1_4=new Array("<img src=" + url+ "/images/db.gif border=0>CIT","","",2,20,140);
		Menu1_4_1=new Array("<img src=" + url+ "/images/db.gif border=0>Customer",url+"/management/cit/citcust/billtocustomer.aspx","",0,20,145);
		Menu1_4_2=new Array("<img src=" + url+ "/images/db.gif border=0>Location",url+"/management/cit/citloct/stops.aspx","",0,20,145);	
			
	
    Menu1_5=new Array("<img src=" + url+ "/images/db.gif border=0>Switch","","",3,20,140);
		Menu1_5_1=new Array("<img src=" + url+ "/images/db.gif border=0>Switch",url+"/management/switch/switch/network.aspx","",0,20,145);
		Menu1_5_2=new Array("<img src=" + url+ "/images/db.gif border=0>Switch Emp.",url+"/management/switch/switchemp/networkemp.aspx","",0,20,145);
		Menu1_5_3=new Array("<img src=" + url+ "/images/db.gif border=0>Switch Contact.",url+"/management/switch/switchcontact/networkcontact.aspx","",0,20,145);		
 		
	 
	Menu1_6=new Array("<img src=" + url+ "/images/db.gif border=0>Alarm Co.","","",2,20,140);
		Menu1_6_1=new Array("<img src=" + url+ "/images/db.gif border=0>Alarm Co.",url+"/management/alarmcomp/alarmcomp/alarmcompany.aspx","",0,20,145);
		Menu1_6_2=new Array("<img src=" + url+ "/images/db.gif border=0>Alarm Co.Emp.",url+"/management/alarmcomp/alarmcompemp/alarmcompanyemployees.aspx","",0,20,145);            

    Menu1_7=new Array("<img src=" + url+ "/images/db.gif border=0>Technical Co.","","",2,20,140);
		Menu1_7_1=new Array("<img src=" + url+ "/images/db.gif border=0>Technical Co.",url+"/management/techcomp/techcomp/techcompany.aspx","",0,20,145);
		Menu1_7_2=new Array("<img src=" + url+ "/images/db.gif border=0>Tech.Co.Emp",url+"/management/techcomp/techcompemp/techcompanyemployees.aspx","",0,20,145);            

    
    Menu1_8=new Array("<img src=" + url+ "/images/db.gif border=0>Service Code","","",7,20,140);
		Menu1_8_1=new Array("<img src=" + url+ "/images/db.gif border=0>Call Class Group",url+"/management/servicecode/callclassgrp/callgroup.aspx","",0,20,145);
		Menu1_8_2=new Array("<img src=" + url+ "/images/db.gif border=0>Call Class Type",url+"/management/servicecode/callclasstype/callclass.aspx","",0,20,145);
		Menu1_8_3=new Array("<img src=" + url+ "/images/db.gif border=0>Problem Code","","",5,20,140);
				Menu1_8_3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Problem Code",url+"/management/servicecode/problemcode/problemcode.aspx","",0,20,145);	
				Menu1_8_3_2=new Array("<img src=" + url+ "/images/db.gif border=0>Swt Problem Code",url+"/management/code mapping/SwtProbC/swtproblemcode.aspx","",0,20,165);
				Menu1_8_3_3=new Array("<img src=" + url+ "/images/db.gif border=0>Cust Problem Code",url+"/management/code mapping/CustProbC/CustProblemCode.aspx","",0,20,165);
				Menu1_8_3_4=new Array("<img src=" + url+ "/images/db.gif border=0>BA Swt Prob Code",url+"/management/code mapping/BASwtProbC/BASwtProblemCode.aspx","",0,20,165);
				Menu1_8_3_5=new Array("<img src=" + url+ "/images/db.gif border=0>BA Cust Prob Code",url+"/management/code mapping/BACustProbC/BACustProblemCode.aspx","",0,20,165);
			
		Menu1_8_4=new Array("<img src=" + url+ "/images/db.gif border=0>Solution Code","","",5,20,140);
				Menu1_8_4_1=new Array("<img src=" + url+ "/images/db.gif border=0>Solution Code",url+"/management/servicecode/solutioncode/solutioncode.aspx","",0,20,145);
				Menu1_8_4_2=new Array("<img src=" + url+ "/images/db.gif border=0>Swt Solution Code",url+"/management/code mapping/SwtSoluC/swtsolutioncode.aspx","",0,20,165);
				Menu1_8_4_3=new Array("<img src=" + url+ "/images/db.gif border=0>Cust Solution Code",url+"/management/code mapping/CustSoluC/CustSolutionCode.aspx","",0,20,165);
				Menu1_8_4_4=new Array("<img src=" + url+ "/images/db.gif border=0>BA Swt Solu Code",url+"/management/code mapping/BASwtSoluC/BASwtSolutionCode.aspx","",0,20,165);
				Menu1_8_4_5=new Array("<img src=" + url+ "/images/db.gif border=0>BA Cust Solu Code",url+"/management/code mapping/BACustSoluC/BACustSolutionCode.aspx","",0,20,165);
	
		Menu1_8_5=new Array("<img src=" + url+ "/images/db.gif border=0>Service Grp",url+"/management/servicecode/servicegrp/servicegrp.aspx","",0,20,145);
		Menu1_8_6=new Array("<img src=" + url+ "/images/db.gif border=0>Service Sub Grp",url+"/management/servicecode/servicesubgrp/servicesubgrp.aspx","",0,20,145);
		Menu1_8_7=new Array("<img src=" + url+ "/images/db.gif border=0>Service",url+"/management/servicecode/service/service.aspx","",0,20,145);
		
		
	
	Menu1_9=new Array("<img src=" + url+ "/images/db.gif border=0>Pin","","",4,20,140);
      Menu1_9_1 = new Array("<img src=" + url+ "/images/db.gif border=0>Branch Pin",url+"/management/pin/bpin/Branchpin.aspx","",0,20,145);
	  Menu1_9_2 = new Array("<img src=" + url+ "/images/db.gif border=0>Employee Pin",url+"/management/pin/bemppin/Employeepin.aspx","",0,20,145);
	  Menu1_9_3 = new Array("<img src=" + url+ "/images/db.gif border=0>Emp Pin Reset ",url+"/management/pin/empreset/resetpin.aspx","",0,20,145);	
	  Menu1_9_4 = new Array("<img src=" + url+ "/images/db.gif border=0>Pin Reset Reason",url+"/management/pin/pinresetreason/PinResetReason.aspx","",0,20,145);	
	 
  
	Menu1_10=new Array("<img src=" + url+ "/images/db.gif border=0>User","","",6,20,140);
      Menu1_10_1 = new Array("<img src=" + url+ "/images/db.gif border=0>Branch Allocation",url+"/management/UserPermission/balcat/userbranch.aspx","",0,20,145);
	  Menu1_10_2 = new Array("<img src=" + url+ "/images/db.gif border=0>User",url+"/management/UserPermission/user/UserInfo.aspx","",0,20,145);
	  Menu1_10_3 = new Array("<img src=" + url+ "/images/db.gif border=0>Group",url+"/management/UserPermission/group/groupinfo.aspx","",0,20,145);
	  Menu1_10_4 = new Array("<img src=" + url+ "/images/db.gif border=0>Page Permission",url+"/management/UserPermission/ppermission/grouppage.aspx","",0,20,145);
	  Menu1_10_5 = new Array("<img src=" + url+ "/images/db.gif border=0>Page",url+"/management/UserPermission/page/pageinfo.aspx","",0,20,145);
	  Menu1_10_6 = new Array("<img src=" + url+ "/images/db.gif border=0>Default Permissions",url+"/management/UserPermission/default/defaultgrouppage.aspx","",0,20,145);
     
   Menu1_11=new Array("<img src=" + url+ "/images/db.gif border=0>General","","",6,20,140);
		Menu1_11_1=new Array("<img src=" + url+ "/images/db.gif border=0>City",url+"/management/general/City/city.aspx","",0,20,145);
		Menu1_11_2=new Array("<img src=" + url+ "/images/db.gif border=0>Country",url+"/management/general/Country/country.aspx","",0,20,145);
		Menu1_11_3=new Array("<img src=" + url+ "/images/db.gif border=0>State",url+"/management/general/State/state.aspx","",0,20,145);
		Menu1_11_4=new Array("<img src=" + url+ "/images/db.gif border=0>Status",url+"/management/general/Status/status.aspx","",0,20,145);
		Menu1_11_5=new Array("<img src=" + url+ "/images/db.gif border=0>Time Zone",url+"/management/general/TimeZone/timezone.aspx","",0,20,145);
		Menu1_11_6=new Array("<img src=" + url+ "/images/db.gif border=0>Zone",url+"/management/general/Zone/zone.aspx","",0,20,145);

  Menu1_12=new Array("<img src=" + url+ "/images/db.gif border=0>Options","","",1,20,140);
		Menu1_12_1=new Array("<img src=" + url+ "/images/db.gif border=0>Option Settings",url+"/management/Options/parameters/parameters.aspx","",0,20,145);
 
	
Menu2=new Array("<img src=" + url+ "/images/db.gif border=0>Master Run","#","",5,20,160);
	Menu2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Master Run",url+"/run/master.aspx","",0,20,145);
	Menu2_2=new Array("<img src=" + url+ "/images/db.gif border=0>By Customer",url+"/run/masterrunatmbycust.aspx","",0,20,145);
	Menu2_3=new Array("<img src=" + url+ "/images/db.gif border=0>By Route",url+"/run/masterrunatm.aspx","",0,20,145);
	Menu2_4=new Array("<img src=" + url+ "/images/db.gif border=0>Copy Master Run",url+"/run/copymasterrun.aspx","",0,20,145);
	Menu2_5=new Array("<img src=" + url+ "/images/db.gif border=0>Remove Atm",url+"/run/atmwiserun.aspx","",0,20,145);




Menu3=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run","#","",5,20,160);
	Menu3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Create Daily Run",url+"/run/dailyrungenerate.aspx","",0,20,145);
	Menu3_2=new Array("<img src=" + url+ "/images/db.gif border=0>Daily Run/Temp Run",url+"/run/dailyruncontrol.aspx","",0,20,145);
	Menu3_3=new Array("<img src=" + url+ "/images/db.gif border=0>Run List",url+"/run/genroutesheet.aspx","",0,20,145);
	Menu3_4=new Array("<img src=" + url+ "/images/db.gif border=0>Transfer ATM",url+"/run/transferatm1.aspx","",0,20,145);
	Menu3_5=new Array("<img src=" + url+ "/images/db.gif border=0>Reasign ATM",url+"/run/reasignatm.aspx","",0,20,145);
	

Menu4=new Array("<img src=" + url+ "/images/db.gif border=0>Route Sheet","#","",1,20,160);
	Menu4_1=new Array("<img src=" + url+ "/images/db.gif border=0>Route Sheet",url+"/run/routsheet.aspx","",0,20,145);

Menu5=new Array("<img src=" + url+ "/images/db.gif border=0>Dispatch","#","",3,20,160);
	Menu5_1=new Array("<img src=" + url+ "/images/db.gif border=0>DispatchList",url+"/dispatch/dispatch.aspx","",0,20,145);
	Menu5_2=new Array("<img src=" + url+ "/images/db.gif border=0>Call Open/Close",url+"/dispatch/dispatchopenclose.aspx","",0,20,145);
	Menu5_3=new Array("<img src=" + url+ "/images/db.gif border=0>Open Call by Cust",url+"/dispatch/opencallbycustomer.aspx","",0,20,145);

Menu6=new Array("<img src=" + url+ "/images/db.gif border=0>Reports","#","",3,20,100);
	Menu6_1=new Array("<img src=" + url+ "/images/db.gif border=0>ATM","#","",5,20,100);
		Menu6_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>TakenOver",url+"/Report/1/toSearch.aspx","",0,20,100);
		Menu6_1_2=new Array("<img src=" + url+ "/images/db.gif border=0>HandeOver",url+"/Report/1/hoSearch.aspx","",0,20,100);
		Menu6_1_3=new Array("<img src=" + url+ "/images/db.gif border=0>Transfer",url+"/Report/1/trSearch.aspx","",0,20,100);
		Menu6_1_4=new Array("<img src=" + url+ "/images/db.gif border=0>OnHold",url+"/Report/1/ohSearch.aspx","",0,20,100);
		Menu6_1_5=new Array("<img src=" + url+ "/images/db.gif border=0>OnResume",url+"/Report/1/orSearch.aspx","",0,20,100);
		
	Menu6_2=new Array("<img src=" + url+ "/images/db.gif border=0>Customer","#","",2,20,100);
		Menu6_2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Detail",url+"/Report/1/custSearch.aspx","",0,20,80);
		Menu6_2_2=new Array("<img src=" + url+ "/images/db.gif border=0>Branch",url+"/Report/1/custbSearch.aspx","",0,20,80);
	
	Menu6_3=new Array("<img src=" + url+ "/images/db.gif border=0>ATM Count",url+"/Report/1/cntatmSearch.aspx","",0,20,100);
	
	