// SkyLux Airlines Client-Side Scripts

function showError(input, span, message) {
    input.addClass('is-invalid').removeClass('is-valid');
    if (span && span.length) {
        span.text(message).show();
    }
}

function clearError(input, span) {
    input.removeClass('is-invalid').addClass('is-valid');
    if (span && span.length) {
        span.text('').hide();
    }
}

function updatePasswordStrength(password) {
    let strengthDiv = $('#password-strength-meter');
    if (!strengthDiv.length && $('#Password').length) {
        // create it dynamically under Password field
        $('#Password').parent().append(`
            <div id="password-strength-meter" class="mt-2" style="display:none;">
                <div class="progress" style="height: 6px; background-color: rgba(0,0,0,0.06);">
                    <div id="strength-bar" class="progress-bar" role="progressbar" style="width: 0%"></div>
                </div>
                <small id="strength-text" class="mt-1 d-block" style="font-size:0.75rem; font-weight:500;"></small>
            </div>
        `);
        strengthDiv = $('#password-strength-meter');
    }
    
    if (!password || password.length === 0) {
        if (strengthDiv.length) strengthDiv.hide();
        return;
    }
    
    if (strengthDiv.length) strengthDiv.show();
    let score = 0;
    if (password.length >= 6) score++;
    if (password.length >= 10) score++;
    if (/[A-Z]/.test(password)) score++;
    if (/[0-9]/.test(password)) score++;
    if (/[^A-Za-z0-9]/.test(password)) score++;
    
    let bar = $('#strength-bar');
    let text = $('#strength-text');
    
    if (score <= 1) {
        bar.css('width', '33%').removeClass('bg-warning bg-success').addClass('bg-danger');
        text.text('Weak password (add capital letters, numbers, or symbols)').css('color', 'var(--emirates-red)');
    } else if (score <= 3) {
        bar.css('width', '66%').removeClass('bg-danger bg-success').addClass('bg-warning');
        text.text('Medium strength').css('color', '#d97706');
    } else {
        bar.css('width', '100%').removeClass('bg-danger bg-warning').addClass('bg-success');
        text.text('Strong password!').css('color', '#16a34a');
    }
}

$(document).ready(function() {
    // Phone validation (03XX-XXXXXXX style check: must start with 03 and be 11 digits)
    $('#Phone').on('input blur', function() {
        let val = $(this).val().replace(/\D/g, ''); // keep only digits
        if (val.length > 11) val = val.substring(0, 11);
        $(this).val(val);
        
        let errorSpan = $('span[data-valmsg-for="Phone"]');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1" data-valmsg-for="Phone"></span>');
            errorSpan = $('span[data-valmsg-for="Phone"]');
        }
        
        if (val.length === 0) {
            showError($(this), errorSpan, "Phone number is required");
        } else if (!val.startsWith('03')) {
            showError($(this), errorSpan, "Phone number must start with 03");
        } else if (val.length !== 11) {
            showError($(this), errorSpan, "Phone number must be exactly 11 digits (e.g., 03001234567)");
        } else {
            clearError($(this), errorSpan);
        }
    });

    // Email validation (must be @gmail.com)
    $('#Email').on('input blur', function() {
        let val = $(this).val().trim();
        let errorSpan = $('span[data-valmsg-for="Email"]');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1" data-valmsg-for="Email"></span>');
            errorSpan = $('span[data-valmsg-for="Email"]');
        }
        
        let emailRegex = /^[a-zA-Z0-9._%+-]+@gmail\.com$/;
        if (val.length === 0) {
            showError($(this), errorSpan, "Email is required");
        } else if (!emailRegex.test(val)) {
            showError($(this), errorSpan, "Email must be a valid Gmail address (e.g., user@gmail.com)");
        } else {
            clearError($(this), errorSpan);
        }
    });

    // Name validation
    $('#Name').on('input blur', function() {
        let val = $(this).val().trim();
        let errorSpan = $('span[data-valmsg-for="Name"]');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1" data-valmsg-for="Name"></span>');
            errorSpan = $('span[data-valmsg-for="Name"]');
        }
        
        let nameRegex = /^[a-zA-Z\s]+$/;
        if (val.length === 0) {
            showError($(this), errorSpan, "Name is required");
        } else if (val.length < 2) {
            showError($(this), errorSpan, "Name must be at least 2 characters");
        } else if (!nameRegex.test(val)) {
            showError($(this), errorSpan, "Name can only contain letters and spaces");
        } else {
            clearError($(this), errorSpan);
        }
    });

    // Password validation & strength
    $('#Password').on('input blur', function() {
        let val = $(this).val();
        let errorSpan = $('span[data-valmsg-for="Password"]');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1" data-valmsg-for="Password"></span>');
            errorSpan = $('span[data-valmsg-for="Password"]');
        }
        
        if (val.length === 0) {
            showError($(this), errorSpan, "Password is required");
        } else if (val.length < 6) {
            showError($(this), errorSpan, "Password must be at least 6 characters");
        } else {
            clearError($(this), errorSpan);
        }
        updatePasswordStrength(val);
        
        if ($('#ConfirmedPassword').length && $('#ConfirmedPassword').val().length > 0) {
            $('#ConfirmedPassword').trigger('input');
        }
    });

    // Confirm password validation
    $('#ConfirmedPassword').on('input blur', function() {
        let val = $(this).val();
        let errorSpan = $('span[data-valmsg-for="ConfirmedPassword"]');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1" data-valmsg-for="ConfirmedPassword"></span>');
            errorSpan = $('span[data-valmsg-for="ConfirmedPassword"]');
        }
        
        let passVal = $('#Password').val();
        if (val.length === 0) {
            showError($(this), errorSpan, "Confirm password is required");
        } else if (val !== passVal) {
            showError($(this), errorSpan, "Passwords do not match");
        } else {
            clearError($(this), errorSpan);
        }
    });

    // Image file check
    $('#imageFile').on('change', function() {
        let file = this.files[0];
        let errorSpan = $(this).siblings('.text-danger');
        if (!errorSpan.length) {
            $(this).after('<span class="text-danger small d-block mt-1"></span>');
            errorSpan = $(this).siblings('.text-danger');
        }
        
        if (file) {
            const maxSize = 5 * 1024 * 1024; // 5MB
            if (file.size > maxSize) {
                showError($(this), errorSpan, "Image file must be less than 5MB");
                this.value = ''; // clear selection
                $('#image-preview').css('background-image', 'none');
            } else {
                clearError($(this), errorSpan);
                let previewDiv = $('#image-preview');
                if (previewDiv.length) {
                    let reader = new FileReader();
                    reader.onload = function(e) {
                        previewDiv.css('background-image', `url(${e.target.result})`).addClass('has-image');
                    };
                    reader.readAsDataURL(file);
                }
            }
        }
    });

    // Form submission double-click protection & validation check
    $('form').on('submit', function(e) {
        let form = $(this);
        
        // Skip check for search forms or simple gets
        if (form.attr('method') && form.attr('method').toLowerCase() === 'get') {
            return;
        }

        // Trigger validations on required fields
        form.find('#Name, #Email, #Phone, #Password, #ConfirmedPassword').trigger('input');

        // Check if there are any validation errors
        if (form.find('.is-invalid').length > 0) {
            e.preventDefault();
            form.find('.is-invalid').first().focus();
            
            // Add shake animation to invalid fields
            form.find('.is-invalid').addClass('shake-anim');
            setTimeout(() => {
                form.find('.is-invalid').removeClass('shake-anim');
            }, 500);
            return;
        }
        
        if (form.data('submitting')) {
            e.preventDefault();
            return;
        }
        
        form.data('submitting', true);
        let btn = form.find('button[type="submit"]');
        if (btn.length) {
            btn.data('original-html', btn.html());
            btn.html('<i class="fa-solid fa-circle-notch fa-spin me-2"></i> Processing...');
            btn.prop('disabled', true);
        }
    });

    // Admin/Staff Sidebar Toggle on Mobile
    $('body').on('click', '.sidebar-toggle-btn', function() {
        $('.dash-sidebar').addClass('show');
        if (!$('.sidebar-backdrop').length) {
            $('body').append('<div class="sidebar-backdrop"></div>');
        }
        setTimeout(() => $('.sidebar-backdrop').addClass('show'), 10);
    });
    
    $('body').on('click', '.sidebar-backdrop, .dash-sidebar .close-sidebar-btn', function() {
        $('.dash-sidebar').removeClass('show');
        $('.sidebar-backdrop').removeClass('show');
        setTimeout(() => $('.sidebar-backdrop').remove(), 300);
    });
});
