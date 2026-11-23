// RailCare Client Interactions
document.addEventListener('DOMContentLoaded', function () {
    // 1. Password Visibility Toggle
    const toggleBtns = document.querySelectorAll('.rc-password-toggle');
    toggleBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            const targetId = this.getAttribute('data-target');
            const input = document.getElementById(targetId);
            if (!input) return;

            const icon = this.querySelector('i');
            if (input.type === 'password') {
                input.type = 'text';
                if (icon) {
                    icon.classList.remove('fa-eye');
                    icon.classList.add('fa-eye-slash');
                }
            } else {
                input.type = 'password';
                if (icon) {
                    icon.classList.remove('fa-eye-slash');
                    icon.classList.add('fa-eye');
                }
            }
        });
    });

    // 2. Complaint Photos Image Preview
    const imageInput = document.getElementById('complaintImagesInput');
    const previewContainer = document.getElementById('imagePreviewContainer');
    if (imageInput && previewContainer) {
        imageInput.addEventListener('change', function () {
            previewContainer.innerHTML = '';
            const files = Array.from(this.files);

            if (files.length > 3) {
                alert('You can upload a maximum of 3 photographs.');
                this.value = '';
                return;
            }

            files.forEach(file => {
                if (file.size > 5 * 1024 * 1024) {
                    alert(`File ${file.name} exceeds the 5MB size limit.`);
                    return;
                }

                if (!['image/jpeg', 'image/png', 'image/jpg'].includes(file.type)) {
                    alert(`File ${file.name} must be a JPG or PNG image.`);
                    return;
                }

                const reader = new FileReader();
                reader.onload = function (e) {
                    const item = document.createElement('div');
                    item.className = 'rc-image-preview-item';
                    item.innerHTML = `<img src="${e.target.result}" alt="Preview" />`;
                    previewContainer.appendChild(item);
                };
                reader.readAsDataURL(file);
            });
        });
    }

    // 3. Copy to Clipboard for Complaint ID
    const copyBtns = document.querySelectorAll('.rc-copy-btn');
    copyBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            const textToCopy = this.getAttribute('data-copy-text');
            if (!textToCopy) return;

            navigator.clipboard.writeText(textToCopy).then(() => {
                const originalHtml = this.innerHTML;
                this.innerHTML = '<i class="fas fa-check text-success me-1"></i> Copied!';
                setTimeout(() => {
                    this.innerHTML = originalHtml;
                }, 2000);
            }).catch(err => {
                console.error('Failed to copy text: ', err);
            });
        });
    });

    // 4. Auto-dismiss alerts after 6 seconds
    const alerts = document.querySelectorAll('.alert.alert-dismissible');
    alerts.forEach(alertEl => {
        setTimeout(() => {
            const alert = bootstrap.Alert.getOrCreateInstance(alertEl);
            if (alert) alert.close();
        }, 6000);
    });

    // 5. Quick Sample Data Fillers (for presentation / testing convenience)
    const demoFillers = document.querySelectorAll('.rc-fill-demo');
    demoFillers.forEach(btn => {
        btn.addEventListener('click', function () {
            const form = this.closest('form');
            if (!form) return;

            const trainNumber = this.getAttribute('data-train-number') || '12951';
            const trainName = this.getAttribute('data-train-name') || 'Mumbai Tejas Rajdhani';
            const coach = this.getAttribute('data-coach') || 'B2';
            const seat = this.getAttribute('data-seat') || '34';
            const boarding = this.getAttribute('data-boarding') || 'Mumbai Central (MMCT)';
            const dest = this.getAttribute('data-dest') || 'New Delhi (NDLS)';
            const desc = this.getAttribute('data-desc') || 'The air conditioning in Coach B2 is blowing warm air and the temperature display shows 31 degrees Celsius.';

            const tNumInput = form.querySelector('[name="TrainNumber"]');
            const tNameInput = form.querySelector('[name="TrainName"]');
            const coachInput = form.querySelector('[name="CoachNumber"]');
            const seatInput = form.querySelector('[name="SeatBerthNumber"]');
            const bInput = form.querySelector('[name="BoardingStation"]');
            const dInput = form.querySelector('[name="DestinationStation"]');
            const descInput = form.querySelector('[name="Description"]');

            if (tNumInput) tNumInput.value = trainNumber;
            if (tNameInput) tNameInput.value = trainName;
            if (coachInput) coachInput.value = coach;
            if (seatInput) seatInput.value = seat;
            if (bInput) bInput.value = boarding;
            if (dInput) dInput.value = dest;
            if (descInput) descInput.value = desc;
        });
    });
});
