$(document).ready(function () {
    $('#ImgFile').bind('change', function () {
        var fileExtension = ['png', 'img', 'jpg', 'jpeg', 'jfif'];
        var filename1 = $('#ImgFile').val();
        var extension = filename1.replace(/^.*\./, '');
        if ($.inArray(extension, fileExtension) == -1) {
            alert("Please select only PNG/IMG/JPG/JFIF files.");
            $(this).val('');
            return true;

        }
        var a = (this.files[0].size);
        //alert(a);
        //if (a > 100000) {
        //    alert('Please Upload Photo1 Less Than 100kb');
        //    $(this).val('');
        //};
    });

});


function EditReport(CHECKLIST_ID, AUDITTIME, LocationAutoId, BRANCHCODE, CHECKLISTTYPE, ChecklistAutoID, imgAutoId, comment, response) {
    document.getElementById("checklisid").value = ChecklistAutoID;
    $("#remark").val(comment);
    $("#response").val(response);
    $("#imageid").val(imgAutoId);
    $("#CHECKLIST_ID").val(CHECKLIST_ID);
    $("#AUDITTIME").val(AUDITTIME);
    $("#LocationAutoId").val(LocationAutoId);
    $("#BRANCHCODE").val(BRANCHCODE);
    $("#CHECKLISTTYPE").val(CHECKLISTTYPE);

    $('#exampleModalmodel').modal('show');
}

function closeModal() {
    $('#exampleModalmodel').modal('hide');
}

function Validation() {
    let ImgFile = $("#ImgFile").val();
    let remark = $("#remark").val();

    let response = $("#response").val();
    let mes = ''
    if (ImgFile == '') {
        mes += 'Image Is Required !';
    }
    if (remark == '') {
        mes += 'Comments Is Required !'
    }
    return mes;
}
function Update() {
    let ImageId = $("#imageid").val();
    let checklisid = $("#checklisid").val();
    let CHECKLIST_ID = $("#CHECKLIST_ID").val();
    let AUDITTIME = $("#AUDITTIME").val();
    let LocationAutoId = $("#LocationAutoId").val();
    let BRANCHCODE = $("#BRANCHCODE").val();
    let CHECKLISTTYPE = $("#CHECKLISTTYPE").val();
    let remark = $("#remark").val();
    let response = $("#response").val();
    var fileInput = $("#ImgFile")[0];

    if (response !== "") {


        if (window.FormData !== undefined) {
            $("#preload").show();
            $("#btnclose").prop("disabled", true);

            var fdata = new FormData();
            fdata.append("ImageId", ImageId);
            fdata.append("checklisid", checklisid);
            fdata.append("remark", remark);
            fdata.append("response", response);
            fdata.append("CHECKLIST_ID", CHECKLIST_ID);
            fdata.append("AUDITTIME", AUDITTIME);
            fdata.append("LocationAutoId", LocationAutoId);
            fdata.append("BRANCHCODE", BRANCHCODE);
            fdata.append("CHECKLISTTYPE", CHECKLISTTYPE);


            if (fileInput.files.length > 0) {
                fdata.append("ImgFile", fileInput.files[0]);
            }

            $.ajax({
                url: '/ApsReportingPortal/BranchNew/Update',
                type: "POST",
                data: fdata,
                contentType: false,
                processData: false,
                success: function (data) {
                    closeModal();
                    alert(data);
                    $("#response").val('');
                    $("#remark").val('');
                    $("#ImgFile").val('');

                    setTimeout(() => {
                        window.location.reload();
                    }, 1000)
                },
                error: function (errormessage) {
                    alert(errormessage.responseText);
                }
            });

        }
    }
    else {
        alert("Response is Required !!")
    }

}


