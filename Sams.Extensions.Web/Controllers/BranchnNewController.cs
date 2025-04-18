using Sams.Extensions.Business;
using Sams.Extensions.Dal;
using Sams.Extensions.Logger;
using Sams.Extensions.Web.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Drawing;
using System.Drawing.Imaging;
using SelectPdf;
using PdfDocument = SelectPdf.PdfDocument;
using Sams.Extensions.Model;
using System.Diagnostics;
using Sams.Extensions.Web;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;
using System.Net.Http;
using Grpc.Core;
using System.Diagnostics.CodeAnalysis;



namespace Sams.Extensions.Web.Controllers
{
    //[CustomAuthorizeAttribute]
    public class BranchNewController : Controller
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        private readonly IMasterBusiness _master;
        private readonly ILoggerManager _loggerManager;
        private readonly IBranchCodeData _dataAccesLayer;
        private readonly PdfSharp.PageSize pageSize;

        public BranchNewController(IMasterBusiness master, ILoggerManager loggerManager, IBranchCodeData dataAccesLayer)
        {
            _master = master;
            _loggerManager = loggerManager;
            _dataAccesLayer = dataAccesLayer;
        }
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            if (username == "Admin" && password == "Admin")
            {
                Session["UserName"] = username;
                return RedirectToAction("Index", "BranchNew");
            }
            {
                ViewBag.msg = "Password and Username Wrong !!";
            }
            return View();
        }

        public ActionResult LogOut()
        {

            Session.Clear();
            return RedirectToAction("Login", "BranchNew");

        }


        public ActionResult MaxAudit(string Branch, string AuditDate, string Location, string ChecklistType, string ShowBranch,string BranchName)
        {



            VEIWMODEL vm = new VEIWMODEL();
            List<MaxAuditReport> mar = new List<MaxAuditReport>();
            List<MaxAuditReport1> mar1 = new List<MaxAuditReport1>();
            MIDHEAD mh = new MIDHEAD();
            MIDHEAD1 mh1 = new MIDHEAD1();
            List<SUBHEADER> sh = new List<SUBHEADER>();
            List<SUBHEADER1> sh1 = new List<SUBHEADER1>();

            //var data = _dataAccesLayer.GetReportValuesV2(Location, Branch, AuditDate, ChecklistType);
            SqlCommand cmd = new SqlCommand("udp_GetMaxReportValuesUpdatedV2_New", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Clientcode", Branch);
            cmd.Parameters.AddWithValue("@LocationautoId", Location);
            cmd.Parameters.AddWithValue("@FromDate", AuditDate);
            //cmd.Parameters.AddWithValue("@ChecklistType", ChecklistType);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            DataSet dset = new DataSet();

            da.Fill(ds);
            if (ds.Tables.Count > 0)
            {

          
                if (ds.Tables[0].Rows.Count > 0 )
            {



                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    mar.Add(new MaxAuditReport
                    {
                        CHECKLIST_ID = Convert.ToInt32(dr["ChecklistId"]),
                        MAINHEADER = Convert.ToString(dr["MainHeader"]),
                        SUBHEADER = Convert.ToString(dr["SubHeader"]),
                        NEWCHECKLISTID = Convert.ToInt32(dr["NewChecklistId"]),
                        NEWCHECKLISTFORORDERBY = Convert.ToInt32(dr["NewChecklistIdForOrderBy"]),
                        CHECKLISTTYPE = Convert.ToString(dr["ChecklistType"]),
                        BRANCHCODE = Convert.ToString(dr["BranchCode"]),
                        TEXT = Convert.ToString(dr["Text"]),
                        REMARKS = Convert.ToString(dr["Remarks"]),
                        ROWCOUNT = Convert.ToInt32(dr["row_count"]),
                        HEADERINDEX = Convert.ToInt32(dr["HeaderIndex"]),
                        IMGAUTO_ID = Convert.ToInt32(dr["ImageAutoId"]),
                        LocationAutoId = Convert.ToInt32(dr["LocationAutoId"]),
                    });
                }
            }
            if ( ds.Tables[1].Rows.Count > 0)
            {


                foreach (DataRow dr in ds.Tables[1].Rows)
                {

                    mh.BRANCHCODE = Convert.ToString(dr["BranchCode"]);
                    mh.BRANCHNAME = Convert.ToString(dr["BranchName"]);
                    mh.FONAME = Convert.ToString(dr["FOName"]);
                    mh.AUDITTIME = Convert.ToString(dr["AuditTime"]);
                    mh.SPOCNAME = Convert.ToString(dr["SpocName"]);
                    mh.SPOCNUMBER = Convert.ToString(dr["SpocNumber"]);
                    mh.CHECKLISTYPE = Convert.ToString(dr["ChecklistType"]);
                    //dset = Fill("select * from MaxLifeChecklistImageMaster where ChecklistType=N'securityGuard' and BranchCode='" + dr["BranchCode"] + "' and USERID='" + dr["FOName"] + "' and  ChecklistId in (31, 37)");
                }
            }
            if (ds.Tables[0].Rows.Count > 0)
            {


                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    sh.Add(new SUBHEADER
                    {
                        MAINHEADER = Convert.ToString(dr["MainHeader"]),

                    });
                    sh.Distinct().OrderBy(x => x.MAINHEADER).ToList();
                }

            }
            if (ds.Tables[2].Rows.Count > 0)
            {


                foreach (DataRow dr in ds.Tables[2].Rows)
                {
                    mar1.Add(new MaxAuditReport1
                    {
                        CHECKLIST_ID = Convert.ToInt32(dr["ChecklistId"]),
                        MAINHEADER = Convert.ToString(dr["MainHeader"]),
                        SUBHEADER = Convert.ToString(dr["SubHeader"]),
                        NEWCHECKLISTID = Convert.ToInt32(dr["NewChecklistId"]),
                        NEWCHECKLISTFORORDERBY = Convert.ToInt32(dr["NewChecklistIdForOrderBy"]),
                        CHECKLISTTYPE = Convert.ToString(dr["ChecklistType"]),
                        BRANCHCODE = Convert.ToString(dr["BranchCode"]),
                        TEXT = Convert.ToString(dr["Text"]),
                        REMARKS = Convert.ToString(dr["Remarks"]),
                        ROWCOUNT = Convert.ToInt32(dr["row_count"]),
                        HEADERINDEX = Convert.ToInt32(dr["HeaderIndex"]),
                        IMGAUTO_ID = Convert.ToInt32(dr["ImageAutoId"]),
                        LocationAutoId = Convert.ToInt32(dr["LocationAutoId"]),
                    });
                }
            }
            if (ds.Tables[3].Rows.Count > 0)
            {


                foreach (DataRow dr in ds.Tables[3].Rows)
                {


                    mh1.BRANCHCODE = Convert.ToString(dr["BranchCode"]);
                    mh1.BRANCHNAME = Convert.ToString(dr["BranchName"]);
                    mh1.FONAME = Convert.ToString(dr["FOName"]);
                    mh1.AUDITTIME = Convert.ToString(dr["AuditTime"]);
                    mh1.SPOCNAME = Convert.ToString(dr["SpocName"]);
                    mh1.SPOCNUMBER = Convert.ToString(dr["SpocNumber"]);
                    mh1.CHECKLISTYPE = Convert.ToString(dr["ChecklistType"]);

                }
            }
            if (ds.Tables[1].Rows.Count > 0)
            {


                dset = Fill("select * from MaxLifeChecklistImageMaster where ChecklistType=N'securityGuard' and BranchCode='" + Branch + "' and USERID='" + ds.Tables[1].Rows[0]["FOName"] + "' and  ChecklistId in (31, 37) and (convert(varchar,cast(datetime as date),106)) ='" + AuditDate + "' ");

            }

            if (ds.Tables[2].Rows.Count > 0)
            {

                foreach (DataRow dr in ds.Tables[2].Rows)
                {
                    sh1.Add(new SUBHEADER1
                    {
                        MAINHEADER = Convert.ToString(dr["MainHeader"]),
                        CHECKLISTID = Convert.ToInt32(dr["CHECKLISTID"]),

                    });
                    //sh1.Distinct().OrderBy(x => x.MAINHEADER).ToList();
                }
            }
            vm.maxaudit = mar;
            vm.midhead = mh;
            vm.subheader = sh;
            vm.maxaudit1 = mar1;
            vm.midhead1 = mh1;
            vm.subheader1 = sh1;
            ViewBag.checklisttype = ChecklistType;
            ViewBag.ShowBranch = ShowBranch;
            ViewBag.Branch = BranchName;

           
            if (dset.Tables.Count > 0 )
            {
                if (dset.Tables.Count > 0 && dset.Tables[0].Rows.Count>0)
                {

                    byte[] byteData = (byte[])dset.Tables[0].Rows[0]["image"];
                    string imreBase64Data = Convert.ToBase64String(byteData);
                    string imgDataURL = string.Format("data:image/jpeg;base64,{0}", imreBase64Data);
                    //Passing image data in viewbag to view
                    ViewBag.Image1 = imgDataURL;
                    if (dset.Tables[0].Rows.Count > 1)
                    {
                        byte[] byteData1 = (byte[])dset.Tables[0].Rows[1]["image"];
                        string imreBase64Data1 = Convert.ToBase64String(byteData1);
                        string imgDataURL1 = string.Format("data:image/jpeg;base64,{0}", imreBase64Data1);
                        //ViewBag.Image1 = dset.Tables[0].Rows[0]["image"];
                        ViewBag.Image2 = imgDataURL1;
                    }
                }
            }
            }
            //var data = _dataAccesLayer.GetReportValuesV2(Location, Branch, AuditDate, ChecklistType);
            return View(vm);




        }
        #region MaxAuditPDF 
        public ActionResult MaxAuditPDF(string Branch, string AuditDate, string Location, string ChecklistType, string branchname)
        {
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;


            string url = $@"https://ifm360.in/apsReportingPortal/BranchNew/MaxAudit?Branch={Branch}&AuditDate={AuditDate}&Location={Location}&ChecklistType={ChecklistType}";



            // Fetch HTML from the URL
            var client = new WebClient();

            string htmlCode = client.DownloadString(url);


            string st = "<style>#btndiv{display:none;}</style>";




            // PDFClass.GeneratePdfAttachment(st+htmlCode, branchname+"-"+Branch+".pdf");




            return RedirectToAction("Index");
        }




        #endregion


        #region EditMaxAudit

        public ActionResult EditMaxAudit(string Branch, string AuditDate, string Location, string ChecklistType,string ShowBranch )
        {



            VEIWMODEL vm = new VEIWMODEL();
            List<MaxAuditReport> mar = new List<MaxAuditReport>();
            List<MaxAuditReport1> mar1 = new List<MaxAuditReport1>();
            MIDHEAD mh = new MIDHEAD();
            MIDHEAD1 mh1 = new MIDHEAD1();
            List<SUBHEADER> sh = new List<SUBHEADER>();
            List<SUBHEADER1> sh1 = new List<SUBHEADER1>();

            //var data = _dataAccesLayer.GetReportValuesV2(Location, Branch, AuditDate, ChecklistType);
            SqlCommand cmd = new SqlCommand("udp_GetMaxReportValuesUpdatedV2_New", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Clientcode", Branch);
            cmd.Parameters.AddWithValue("@LocationautoId", Location);
            cmd.Parameters.AddWithValue("@FromDate", AuditDate);
            //cmd.Parameters.AddWithValue("@ChecklistType", ChecklistType);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            DataSet dset = new DataSet();

            da.Fill(ds);
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                mar.Add(new MaxAuditReport
                {
                    ChecklistAutoID = Convert.ToInt32(dr["ChecklistAutoID"]),
                    CHECKLIST_ID = Convert.ToInt32(dr["ChecklistId"]),
                    MAINHEADER = Convert.ToString(dr["MainHeader"]),
                    SUBHEADER = Convert.ToString(dr["SubHeader"]),
                    NEWCHECKLISTID = Convert.ToInt32(dr["NewChecklistId"]),
                    NEWCHECKLISTFORORDERBY = Convert.ToInt32(dr["NewChecklistIdForOrderBy"]),
                    CHECKLISTTYPE = Convert.ToString(dr["ChecklistType"]),
                    BRANCHCODE = Convert.ToString(dr["BranchCode"]),
                    TEXT = Convert.ToString(dr["Text"]),
                    REMARKS = Convert.ToString(dr["Remarks"]),
                    ROWCOUNT = Convert.ToInt32(dr["row_count"]),
                    HEADERINDEX = Convert.ToInt32(dr["HeaderIndex"]),
                    IMGAUTO_ID = Convert.ToInt32(dr["ImageAutoId"]),
                    LocationAutoId = Convert.ToInt32(dr["LocationAutoId"]),
                });
            }
            foreach (DataRow dr in ds.Tables[1].Rows)
            {

                mh.BRANCHCODE = Convert.ToString(dr["BranchCode"]);
                mh.BRANCHNAME = Convert.ToString(dr["BranchName"]);
                mh.FONAME = Convert.ToString(dr["FOName"]);
                mh.AUDITTIME = Convert.ToString(dr["AuditTime"]);
                mh.SPOCNAME = Convert.ToString(dr["SpocName"]);
                mh.SPOCNUMBER = Convert.ToString(dr["SpocNumber"]);
                mh.CHECKLISTYPE = Convert.ToString(dr["ChecklistType"]);
                //dset = Fill("select * from MaxLifeChecklistImageMaster where ChecklistType=N'securityGuard' and BranchCode='" + dr["BranchCode"] + "' and USERID='" + dr["FOName"] + "' and  ChecklistId in (31, 37)");
            }
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                sh.Add(new SUBHEADER
                {
                    MAINHEADER = Convert.ToString(dr["MainHeader"]),

                });
                sh.Distinct().OrderBy(x => x.MAINHEADER).ToList();
            }
            foreach (DataRow dr in ds.Tables[2].Rows)
            {
                mar1.Add(new MaxAuditReport1
                {
                    ChecklistAutoID = Convert.ToInt32(dr["ChecklistAutoID"]),
                    CHECKLIST_ID = Convert.ToInt32(dr["ChecklistId"]),
                    MAINHEADER = Convert.ToString(dr["MainHeader"]),
                    SUBHEADER = Convert.ToString(dr["SubHeader"]),
                    NEWCHECKLISTID = Convert.ToInt32(dr["NewChecklistId"]),
                    NEWCHECKLISTFORORDERBY = Convert.ToInt32(dr["NewChecklistIdForOrderBy"]),
                    CHECKLISTTYPE = Convert.ToString(dr["ChecklistType"]),
                    BRANCHCODE = Convert.ToString(dr["BranchCode"]),
                    TEXT = Convert.ToString(dr["Text"]),
                    REMARKS = Convert.ToString(dr["Remarks"]),
                    ROWCOUNT = Convert.ToInt32(dr["row_count"]),
                    HEADERINDEX = Convert.ToInt32(dr["HeaderIndex"]),
                    IMGAUTO_ID = Convert.ToInt32(dr["ImageAutoId"]),
                    LocationAutoId = Convert.ToInt32(dr["LocationAutoId"]),
                });
            }
            foreach (DataRow dr in ds.Tables[3].Rows)
            {


                mh1.BRANCHCODE = Convert.ToString(dr["BranchCode"]);
                mh1.BRANCHNAME = Convert.ToString(dr["BranchName"]);
                mh1.FONAME = Convert.ToString(dr["FOName"]);
                mh1.AUDITTIME = Convert.ToString(dr["AuditTime"]);
                mh1.SPOCNAME = Convert.ToString(dr["SpocName"]);
                mh1.SPOCNUMBER = Convert.ToString(dr["SpocNumber"]);
                mh1.CHECKLISTYPE = Convert.ToString(dr["ChecklistType"]);

            }
            dset = Fill("select * from MaxLifeChecklistImageMaster where ChecklistType=N'securityGuard' and BranchCode='" + Branch + "' and USERID='" + ds.Tables[1].Rows[0]["FOName"] + "' and  ChecklistId in (31, 37) and (convert(varchar,cast(datetime as date),106)) ='" + AuditDate + "' ");
            foreach (DataRow dr in ds.Tables[2].Rows)
            {
                sh1.Add(new SUBHEADER1
                {
                    MAINHEADER = Convert.ToString(dr["MainHeader"]),
                    CHECKLISTID = Convert.ToInt32(dr["CHECKLISTID"]),

                });
                //sh1.Distinct().OrderBy(x => x.MAINHEADER).ToList();
            }
            vm.maxaudit = mar;
            vm.midhead = mh;
            vm.subheader = sh;
            vm.maxaudit1 = mar1;
            vm.midhead1 = mh1;
            vm.subheader1 = sh1;
            ViewBag.checklisttype = ChecklistType;
            if (dset.Tables[0].Rows.Count > 0)
            {
                byte[] byteData = (byte[])dset.Tables[0].Rows[0]["image"];
                string imreBase64Data = Convert.ToBase64String(byteData);
                string imgDataURL = string.Format("data:image/jpeg;base64,{0}", imreBase64Data);
                //Passing image data in viewbag to view
                ViewBag.Image1 = imgDataURL;
                if (dset.Tables[0].Rows.Count > 1)
                {
                    byte[] byteData1 = (byte[])dset.Tables[0].Rows[1]["image"];
                    string imreBase64Data1 = Convert.ToBase64String(byteData1);
                    string imgDataURL1 = string.Format("data:image/jpeg;base64,{0}", imreBase64Data1);
                    //ViewBag.Image1 = dset.Tables[0].Rows[0]["image"];
                    ViewBag.Image2 = imgDataURL1;
                }
            }
            //var data = _dataAccesLayer.GetReportValuesV2(Location, Branch, AuditDate, ChecklistType);
            return View(vm);




        }



        #endregion


        public DataSet Fill(string sql)
        {
            DataSet ds = new DataSet();

            using (SqlConnection sqcon = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                try
                {
                    SqlCommand sqcmd = new SqlCommand(sql, sqcon);
                    sqcmd.CommandTimeout = 0;
                    SqlDataAdapter SqlDa = new SqlDataAdapter(sqcmd);
                    SqlDa.Fill(ds);

                }
                catch (Exception exce)
                {
                    throw exce;
                }
            }
            return ds;
        }

        public string ExecQuery(string query)
        {
            using (SqlConnection sqcon = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
            {
                SqlTransaction SqlTran = null;
                DataTable dt = new DataTable();
                try
                {
                    if (sqcon.State == ConnectionState.Open)
                    { sqcon.Close(); }
                    sqcon.Open();
                    SqlTran = sqcon.BeginTransaction();
                    SqlCommand sqcmd = new SqlCommand(query, sqcon, SqlTran);
                    sqcmd.CommandTimeout = 0;

                    SqlDataAdapter SqlDa = new SqlDataAdapter(sqcmd);
                    SqlDa.Fill(dt);

                    SqlTran.Commit();
                    if (dt.Rows.Count > 0)
                    {
                        query = dt.Rows[0]["Message"].ToString();
                    }
                    else
                    {
                        query = "Successfull";
                    }
                }
                catch (Exception exce)
                {
                    throw exce;
                }
                finally
                {
                    sqcon.Close();
                }
            }
            return query;
        }
        // GET: Branch

        #region Index
        public ActionResult Index()
        {


            try
            {
                if (Session["UserName"] != null)
                {
                    ViewBag.UserName = Session["UserName"].ToString();
                }

                var vm = MaxAuditViewModel.DefaultInstance;
                if (TempData["MaxData"] != null)
                {
                    vm = (MaxAuditViewModel)TempData["MaxData"];
                }
                var companies = _master.FetchCompanyDetails();
                vm.Companies = companies.ToSelectList("CompanyCode", "CompanyDesc");
                //vm.CurrentCompany = (Session["UserInfo"] as Account).Company;
                if (!string.IsNullOrEmpty(vm.CurrentCompany))
                {
                    var locations = _master.FetchLocations(vm.CurrentCompany, "All");
                    vm.Locations = locations.ToSelectList("LocationAutoId", "Locationdesc");
                }
                var checkListTypes = _dataAccesLayer.FetchChecklistTypes();
                vm.ChecklistTypes = checkListTypes.ToSelectList("Id", "DisplayLabel");
                var selectedCheckList = checkListTypes.SingleOrDefault(chk => chk.Id.ToString() == vm.SelectedChecklistType);
                var data = _dataAccesLayer.FetchClientCodeV2(vm.CurrentLocation, vm.FromDate.ToString("dd-MMM-yyyy"), vm.ToDate.ToString("dd-MMM-yyyy"), selectedCheckList != null ? selectedCheckList.CheckListType : "");
                vm.BranchDetails = data;

                return View(vm);
            }
            catch (Exception ex)
            {
                _loggerManager.LogError($"Exception in Index {ex}");
                throw;
            }
        }

        #endregion

        [HttpPost]
        public ActionResult Search()
        {
            var vm = MaxAuditViewModel.DefaultInstance;
            //vm.SelectedChecklistType = Request.Form["SelectedChecklistType"].ToString();
            vm.CurrentLocation = Request.Form["CurrentLocation"].ToString();
            vm.FromDate = Convert.ToDateTime(Request.Form["Fromdate"]);
            vm.ToDate = Convert.ToDateTime(Request.Form["ToDate"]);
            TempData["MaxData"] = vm;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult FetchLocations(string CompanyCode, string RegionCode)
        {
            var locations = _master.FetchLocations(CompanyCode, RegionCode);
            var locationList = locations.ToSelectList("LocationAutoId", "Locationdesc");
            return Json(locationList, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult FetchRegions(string CompanyCode)
        {
            var locations = _master.FetchRegions(CompanyCode);
            var locationList = locations.ToSelectList("RegionName", "RegiRegionDescriptiononName");
            return Json(locationList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Details(string Branch, string AuditDate, string Location, string ChecklistType)
        {
            var data = _dataAccesLayer.GetReportValuesV2(Location, Branch, AuditDate, ChecklistType);
            return View(data);
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Export()
        {
            try
            {
                //string location = Request.Form["Location"].ToString();
                //string branch = Request.Form["Branch"].ToString();
                //string auditdate = Request.Form["AuditDate"].ToString();
                //string checkListType = Request.Form["CheckListType"].ToString();
                //var viewMoreUrl = ConfigurationManager.AppSettings["MaxReportImageEndpoint"].ToString();
                //viewMoreUrl += $"?AuditDate={auditdate}&Location={location}&Branch={branch}";
                //var data = _dataAccesLayer.GetReportValuesV2(location, branch, auditdate, checkListType);
                //Document pdfDoc = new Document(PageSize.A4, 0, 0, 0, 0);
                //PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
                //pdfDoc.Open();
                //PdfReportBuilder builder = new PdfReportBuilder(pdfDoc, _dataAccesLayer);
                //builder.CreateHeader(data.Header);
                //builder.CreateDetails(data.MasterdetailList, viewMoreUrl,checkListType);
                //pdfWriter.CloseStream = false;
                //pdfDoc.Close();
                //Response.Buffer = true;
                //Response.ContentType = "application/pdf";
                //Response.AddHeader("content-disposition", $"attachment;filename={data.Header.BranchName.Trim()}.pdf");
                //Response.Cache.SetCacheability(HttpCacheability.NoCache);
                //Response.Write(pdfDoc);
                //Response.End();

            }
            catch (Exception ex)
            {
                _loggerManager.LogError(ex.Message + Environment.NewLine + ex.StackTrace);
            }
            return View();
        }

        [AllowAnonymous]
        public ActionResult RetrieveImage(int ImageId)
        {
            byte[] cover = _dataAccesLayer.GetImageById(ImageId, true);
            if (cover == null)
            {
                string path = Server.MapPath("~/Images/NoImagesFound.jpg");
                cover = System.IO.File.ReadAllBytes(path);
            }


            byte[] compressedImage = CompressImage(cover, 50);

            return File(compressedImage, "image/jpeg");
            //byte[] cover = _dataAccesLayer.GetImageById(ImageId, true);
            //if (cover != null)
            //{
            //    return File(cover, "image/jpg");
            //}
            //else
            //{
            //    string path = Server.MapPath("~/Images/NoImagesFound.jpg");

            //    //Read the File data into Byte Array.
            //    byte[] bytes = System.IO.File.ReadAllBytes(path);

            //    //Send the File to Download.
            //    return File(bytes, "image/jpg");
            //}
        }


        [AllowAnonymous]
        public ActionResult RetrieveImage2(int ImageId)
        {

            byte[] cover = _dataAccesLayer.GetImageById(ImageId, true);
            if (cover != null)
            {
                return File(cover, "image/jpg");
            }
            else
            {
                string path = Server.MapPath("~/Images/NoImagesFound.jpg");

                //Read the File data into Byte Array.
                byte[] bytes = System.IO.File.ReadAllBytes(path);

                //Send the File to Download.
                return File(bytes, "image/jpg");
            }
        }
        private byte[] CompressImage(byte[] imageBytes, long quality)
        {
            using (MemoryStream inputStream = new MemoryStream(imageBytes))
            {
                using (Image image = Image.FromStream(inputStream))
                {
                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        ImageCodecInfo jpgEncoder = GetEncoder(ImageFormat.Jpeg);
                        EncoderParameters encoderParams = new EncoderParameters(1);
                        encoderParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);


                        image.Save(outputStream, jpgEncoder, encoderParams);
                        return outputStream.ToArray();
                    }
                }
            }
        }



        private ImageCodecInfo GetEncoder(ImageFormat format)
        {
            return ImageCodecInfo.GetImageDecoders()
                   .FirstOrDefault(codec => codec.FormatID == format.Guid);
        }
        [AllowAnonymous]
        public ActionResult ViewMore(string CheckListId, string AuditDate, string Location, string Branch, string CheckListType)
        {
            var images = _dataAccesLayer.FetchCheckListImageList(Location, Branch, AuditDate, CheckListId, true, CheckListType);
            return View(images);
        }

        public ActionResult SetImage(byte[] image)
        {
            if (image != null)
            {
                return File(image, "image/jpg");
            }
            else
            {
                string path = Server.MapPath("~/Images/NoImagesFound.jpg");

                //Read the File data into Byte Array.
                byte[] bytes = System.IO.File.ReadAllBytes(path);

                //Send the File to Download.
                return File(bytes, "image/jpg");
            }
        }

        [HttpPost]

        public JsonResult Delete(string clientCode, string auditdate)
        {
            string msg = "";

            try
            {


                string query = $@"delete from MaxLifeChecklistMaster where BranchCode='{clientCode}' and (convert(varchar,cast(ChecklistTime as date),106)) = '{auditdate}'; delete from MaxLifeChecklistImageMaster where BranchCode='{clientCode}' and (convert(varchar,cast(datetime as date),106)) = '{auditdate}'";

                msg = ExecQuery(query);


            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Json(msg);
        }

        public JsonResult Update(HttpPostedFileBase ImgFile, string ImageId, string checklisid, string remark, string response, string CHECKLIST_ID, string AUDITTIME, string LocationAutoId, string BRANCHCODE, string CHECKLISTTYPE)
        {
            // string _FileName = Path.GetFileName(ImgFile.FileName);
            string msg = "";

            try
            {
                string base64String = null;


                if (ImgFile != null && ImgFile.ContentLength > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        ImgFile.InputStream.CopyTo(ms);
                        byte[] imageBytes = ms.ToArray();


                        base64String = Convert.ToBase64String(imageBytes, 0, imageBytes.Length);
                        byte[] imageBytes3 = Convert.FromBase64String(base64String);
                        var ds = new DataSet();

                        using (var scn = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString))
                        {
                            SqlCommand command;
                            command = new SqlCommand("Udp_UpdateImageandRamark", scn);
                            command.CommandType = CommandType.StoredProcedure;

                            command.Parameters.Add("@ImageAutoId", SqlDbType.Int).Value = ImageId;
                            command.Parameters.Add("@CHECKLIST_ID", SqlDbType.Int).Value = CHECKLIST_ID;
                            command.Parameters.Add("@AUDITTIME", SqlDbType.VarChar).Value = AUDITTIME;
                            command.Parameters.Add("@LocationAutoId", SqlDbType.VarChar).Value = LocationAutoId;
                            command.Parameters.Add("@BRANCHCODE", SqlDbType.VarChar).Value = BRANCHCODE;
                            command.Parameters.Add("@CHECKLISTTYPE", SqlDbType.VarChar).Value = CHECKLISTTYPE;
                            if (imageBytes3 != null && imageBytes3.Length > 0)
                            {
                                command.Parameters.Add("@Image", SqlDbType.Image).Value = (object)imageBytes3 ?? DBNull.Value;
                            }
                            else
                            {
                                command.Parameters.Add("@Image", SqlDbType.Image).Value = (object)imageBytes3 ?? DBNull.Value;
                            }
                            scn.Open();
                            var adapter = new SqlDataAdapter(command);
                            adapter.Fill(ds);

                            scn.Close();

                        }



                    }


                }
                string query = $@"UPDATE MaxLifeChecklistMaster SET Remarks='{remark}',text='{response}' WHERE ChecklistAutoID='{checklisid}'";
                msg = ExecQuery(query);


            }
            catch (Exception ex)
            {
                msg = ex.Message;
            }

            return Json(msg);
        }
        [HttpPost]
        public ActionResult Makepdf( string htmlContent, string branchname = "",string branchcode = "")
        {
            if (string.IsNullOrEmpty(htmlContent))
                return new HttpStatusCodeResult(400, "HTML content is required");

            try
            {
               FileContentResult file = (FileContentResult)EdgePublish(htmlContent, TransmitMethod.Attachment, branchname+"-"+branchcode+".pdf");
                return  file;
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }


     
            public enum TransmitMethod
            {
                None,
                Attachment,
                Inline
            }

            public void  GeneratePdf(string url, string filePath)
            {
                using (var p = new Process())
                {
                    p.StartInfo.FileName = "msedge";
                    p.StartInfo.Arguments = $"--headless --disable-gpu --run-all-compositor-stages-before-draw --print-to-pdf=\"{filePath}\" {url}";
                    p.Start();
                    p.WaitForExit();
                }
            }

            public ActionResult GeneratePdfInline(string html)
            {
                return EdgePublish(html, TransmitMethod.Inline, null);
            }

            public ActionResult GeneratePdfAttachment(string html, string filenameWithPdf)
            {
                return EdgePublish(html, TransmitMethod.Attachment, filenameWithPdf);
            }

            public ActionResult EdgePublish(string html, TransmitMethod transmitMethod, string filename)
            {
            try
            {

          
                
                string folderTemp = Server.MapPath("~/temp/pdf");

                if (!Directory.Exists(folderTemp))
                {
                    Directory.CreateDirectory(folderTemp);
                }

                string randomStr = new Random().Next(100000000, int.MaxValue).ToString();
                string fileHtml = Path.Combine(folderTemp, $"{randomStr}.html");
                string filePdf = Path.Combine(folderTemp, $"{randomStr}.pdf");

                System.IO.File.WriteAllText(fileHtml, html);

                string url = Url.Content("~/temp/pdf/" + $"{randomStr}.html");
                GeneratePdf(Request.Url.Scheme + "://" + Request.Url.Authority + url, filePdf);

                byte[] pdfBytes = System.IO.File.ReadAllBytes(filePdf);
            System.IO.File.Delete(fileHtml);
            System.IO.File.Delete(filePdf);

            string contentDisposition = transmitMethod == TransmitMethod.Attachment
                    ? $"attachment; filename=\"{filename}\""
                    : "inline";

                return File(pdfBytes, "application/pdf", contentDisposition);
            }
            catch (Exception ex)
            {
                return new HttpStatusCodeResult(500, "Error: " + ex.Message);
            }
        }



        

    }
}