var NoOffFirstLineMenus=3; 
var LowBgColor='#eeeeee';
var LowSubBgColor='#eeeeee';
var HighBgColor='#8CAEE1';
var HighSubBgColor='#8CAEE1';
var FontLowColor='#000000';
var FontSubLowColor='black';
var FontHighColor='#000000';
var FontSubHighColor='white';
var BorderColor='';
var BorderSubColor='#a5acb2';
var BorderWidth=0;
var BorderBtwnElmnts=1;
var FontFamily = "verdana,arial,Tahoma,comic sans ms,technical";
var FontSize=10;
var FontBold=1;
var FontItalic=0;
var MenuTextCentered='left';
var MenuCentered='left';
var MenuVerticalCentered='top';
var ChildOverlap=.2;
var ChildVerticalOverlap=.2;
var StartTop=90;
var StartLeft=5;
var VerCorrect=0;
var HorCorrect=0;
var LeftPaddng=0;
var TopPaddng=0;
var FirstLineHorizontal=0;
var MenuFramesVertical=1;
var DissapearDelay=300;
var TakeOverBgColor=1;
var FirstLineFrame='navig';
var SecLineFrame='space';
var DocTargetFrame='space';
var TargetLoc='';
var HideTop=0;
var MenuWrap=1;
var RightToLeft=0;
var UnfoldsOnClick=0;
var WebMasterCheck=0;
var ShowArrow=1;
var KeepHilite=1;
var tri = url + "/images/tri.gif";
var tridown = url +  "/images/trileft.gif";
var trileft = url + "/images/trileft.gif";
var Arrws=[ tri,5,10,tridown,10,5,trileft,5,10];

 function BeforeStart(){return} 
 function AfterBuild(){return} 
 function BeforeFirstOpen(){return} 
 function AfterCloseAll(){return} 

Menu1=new Array("<img src=" + url+ "/images/db.gif border=0>e-Routing ","","",1,20,140); 
  Menu1_1=new Array("<img src=" + url+ "/images/db.gif border=0>MIS","# ","",1,20,250);
      Menu1_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Attendance Report","http://"+servername+"/bass/MIS/AMPMDelayReport.aspx ","",0,20,260);
Menu2=new Array("<img src=" + url+ "/images/db.gif border=0>e-Masters ","","",1,20,140); 
  Menu2_1=new Array("<img src=" + url+ "/images/db.gif border=0>Employee Master","# ","",1,20,250);
      Menu2_1_1=new Array("<img src=" + url+ "/images/db.gif border=0>Employee Details","http://"+servername+"/bass/management/branch/bemp/branchemployees.aspx ","",0,20,260);
Menu3=new Array("<img src=" + url+ "/images/db.gif border=0>e-HRMS ","","",3,20,140); 
  Menu3_1=new Array("<img src=" + url+ "/images/db.gif border=0>Employee Sepration","http://"+servername+"/HRMS/EmployeeDetails.aspx ","",0,20,260);
  Menu3_2=new Array("<img src=" + url+ "/images/db.gif border=0>Branch Upload","http://"+servername+"/HRMS/BranchUpload.aspx ","",0,20,260);
  Menu3_3=new Array("<img src=" + url+ "/images/db.gif border=0>Approved Employee Detail","http://"+servername+"/HRMS/ApprovedEmployeeDetail.aspx ","",0,20,260);

