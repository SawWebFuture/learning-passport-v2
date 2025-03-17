$(function () {
    var mandatoryfields = [];
    var nonmandatoryfields = [];

    function ValidateProfileForm() {
        return ValidateCustomFields();
    }

    function ValidateCustomFields() {
        for (var i in mandatoryfields) {
            if ($("#" + BuildControlId(mandatoryfields[i])).val().trim().length == 0) {
                alert((window).FillAllRequiredFields);
                return false;
            }
        }
        $('#SuccessMessage').addClass('hide-alert');
        $('#InvalideImgSize').addClass('hide-alert');
        $('#ErrorMessage').addClass('hide-alert');
        UpdateProfileFields();
    }

    $("#btnSubmit").click(function () {
        ValidateProfileForm();
    });
    $("#cancelUpdateProfile").click(function () {
            window.location.href = "/";
    });
    $("#InvalideImgSize button").click(function () {
        $('#InvalideImgSize').addClass('hide-alert');
    })

    $("#SuccessMessage button").click(function () {
        $('#SuccessMessage').addClass('hide-alert');
    })

    $("#ErrorMessage button").click(function () {
        $('#ErrorMessage').addClass('hide-alert');
    })


    $.ajax({
        type: "GET",
        url: "/api/v1/Profile/Fields",
        headers: (window).AntiforgeryHeader,
        success: function (profileFields) {
            $.ajax({
                type: "GET",
                url: "/api/v1/Profile",
                headers: (window).AntiforgeryHeader,
                success: function (profiledata) {
                    BuildCustomProfileFields(profileFields, profiledata)
                },
                error: function (err) {

                }
            });
        },
        error: function (err) {

        }
    });

    function BuildControlId(fieldName)
    {
        return fieldName.replace(/[!"#$%&'()*+,.\/:;<=>?@[\\\]^`{|}~]/g, "").replace(/[_\s]/g, '-');
    }
    function BuildCustomProfileFields(profileFields, profiledata) {
        profileFields.sort(function (a, b) { return (a.DisplayOrder > b.DisplayOrder) ? 1 : ((b.DisplayOrder > a.DisplayOrder) ? -1 : 0); });
        var htmlstring = "";
        $.each(profileFields, function (index, profileField) {
            //ProfilePicUrl MappingId = -4 
            if (profileField.MappingId == -4)
            {
                if (profiledata[profileField.Name] && $.trim(profiledata[profileField.Name]) != "") {
                    $("#profileImage").attr("src", profiledata[profileField.Name]);
                }
                else {
                    $("#profileImage").attr("src", '/Content/images/blank_profile.png');
                }
            }
            else if (profileField.MappingId == -5)
            {
                if (profiledata[profileField.Name] && $.trim(profiledata[profileField.Name]) != "") {
                    $("#PrivacyUrl").prop("href",profiledata[profileField.Name]);
                    $("#TandC").show();
                }
            }
            else
            {
                if (profileField.Mandatory == true) {
                    mandatoryfields.push(profileField.Name);
                }
                else {
                    nonmandatoryfields.push(profileField.Name);
                }

                if (profileField.Type == "String") {
                    htmlstring += GetHtmlForTextBox(profileField, profiledata);
                }
                else if (profileField.Type == "Dropdown") {
                    htmlstring += GetHtmlForDropdown(profileField, profiledata);
                }
            }
        });
        $("#customprofileform").html(htmlstring);
    }



    function GetHtmlForTextBox(profileField, profiledata) {
        var classname = "col-md-6";
        //Authentication identity MappingId = -3 
        if (profileField.MappingId == -3) {
            classname = "col-md-12";
        }
        var html = '<div class=' + classname + '>' +
            '<div class="control-group">' +
            '<label class="label-control">' + profileField.Name + '</label>' +
            '<input type="text" ' + (profileField.Editable == false ? 'disabled=disabled' : " ") + ' name=' + BuildControlId(profileField.Name) + ' class="form-control" id=' + BuildControlId(profileField.Name) + ' value="' + (profiledata[profileField.Name] ? profiledata[profileField.Name] : "") + '" />' +
            (profileField.Mandatory == true ? "<span class='required'>*</span>" : "") +
            '</div>' +
            '</div>';
        return html;
    }

    function GetHtmlForDropdown(profileField, profiledata) {
        var html = '<div class="col-md-6">' +
            '<div class="control-group">' +
            '<label class="label-control">' + profileField.Name + '</label>' +
            '<select ' + (profileField.Editable == false ? 'disabled=disabled' : " ") + '  name=' + BuildControlId(profileField.Name) + ' id=' + BuildControlId(profileField.Name) + '>' +
            BuildOptions(profileField, profiledata) +
            '</select>' +
            (profileField.Mandatory == true ? "<span class='required'>*</span>" : "") +
            '</div>' +
            '</div>';

        return html;
    }

    function BuildOptions(profileField, profiledata) {
        var options = "";
        options += "<option value=''>" + (window).SelectOption + "</option>";
        $.each(profileField.PossibleValues, function (index, value) {
            if (profiledata[profileField.Name] && value == profiledata[profileField.Name]) {
                options += "<option value='" + value + "' selected>" + value + "</option>";
            }
            else {
                options += "<option value='" + value + "'>" + value + "</option>";
            }

        });
        return options;
    }

    function UpdateProfilePicture() {
        var image = ($("#profilePic")[0]).files[0];
        var uploadFiles = new FormData();
        uploadFiles.append("profileImageKey", image);
        $.ajax({
            type: "POST",
            url: "/api/v1/Profile/Picture",
            processData: false,
            contentType: false,
            data: uploadFiles,
            headers: (window).AntiforgeryHeader,
            success: function (data) {
                $('#SuccessMessage').removeClass('hide-alert');
                $('#InvalideImgSize').addClass('hide-alert');
                $('#ErrorMessage').addClass('hide-alert');
            },
            error: function (jqXHR, textStatus, errorThrown) {
                $('#ErrorMessage').removeClass('hide-alert');
                $('#SuccessMessage').addClass('hide-alert');
                $('#InvalideImgSize').addClass('hide-alert');
            }
        });
    }

    function UpdateProfileFields() {
        var fieldobject = {}
        for (var i in mandatoryfields) {
            fieldobject[mandatoryfields[i]] = $("#" + BuildControlId(mandatoryfields[i])).val().trim();
        }

        for (var i in nonmandatoryfields) {
            fieldobject[nonmandatoryfields[i]] = $("#" + BuildControlId(nonmandatoryfields[i])).val().trim();
        }

        $.ajax({
            type: "PUT",
            url: "/api/v1/Profile",
            data: JSON.stringify(fieldobject),
            headers: (window).AntiforgeryHeader,
            success: function (data) {
                if ($.trim((window).RedirectUrl) != "") {
                    (window).location = (window).RedirectUrl;
                }
                else {
                    if ($("#profilePic")[0] && ($("#profilePic")[0] ).files[0]) {
                        UpdateProfilePicture();
                    }
                    else {
                        $('#SuccessMessage').removeClass('hide-alert');
                        $('#InvalideImgSize').addClass('hide-alert');
                        $('#ErrorMessage').addClass('hide-alert');
                    }
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                $('#ErrorMessage').removeClass('hide-alert');
                $('#SuccessMessage').addClass('hide-alert');
                $('#InvalideImgSize').addClass('hide-alert');
            }
        });
    }

});

function readUrl(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        //Onload will trigger once Read from File or Blob completes
        reader.onload = function (event) {
            if (event && event.target) //  null check
                $('#profileImage').attr('src', (event.target ).result);
        }
        // To read from File or Blob
        reader.readAsDataURL(input.files[0]);
    }
}


ValidateFileExtension('#profilePic', (window).extArray, (window).errorMsg);

$(document).on('change', "#profilePic", function () {
    if (this.files[0]) {
        var imageSize = this.files[0].size;
        if (Math.round(imageSize / 1024) > (window).MaxSize) {
            $('#InvalideImgSize').removeClass('hide-alert');
            $('#ErrorMessage').addClass('hide-alert');
            $('#SuccessMessage').addClass('hide-alert');
            $(this).val('');
            $('#profileImage').removeAttr('src');
        }
        else {
            if (!$('#InvalideImgSize').hasClass('hide-alert')) {
                $('#InvalideImgSize').addClass('hide-alert');
            }
        }
    }
    readUrl(this);
});