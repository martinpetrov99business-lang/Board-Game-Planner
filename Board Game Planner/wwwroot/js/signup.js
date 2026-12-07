document.querySelectorAll('.js-signup-form').forEach(form => {
    form.addEventListener('submit', async e => {
        e.preventDefault();

        const button = form.querySelector('button');
        const messageBox = document.getElementById('ajax-message');

        button.disabled = true;

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            });

            if (response.redirected) {
                window.location.href = response.url;
                return;
            }

            if (!response.ok ||
                !response.headers.get('content-type')?.includes('application/json')) {
                throw new Error('Unexpected response.');
            }

            const result = await response.json();

            const countId = form.dataset.countId || 'signed-up-count';

            document.getElementById(countId).textContent = result.signedUpCount;

            form.action = result.isJoined
                ? form.dataset.leaveUrl
                : form.dataset.joinUrl;

            button.textContent = result.isJoined ? 'Leave' : 'Join';

            if (form.dataset.countId) {
                button.className = result.isJoined
                    ? 'btn btn-sm btn-outline-danger'
                    : 'btn btn-sm btn-success';
            }
            else {
                button.className = result.isJoined
                    ? 'btn btn-danger'
                    : 'btn btn-success';
            }

            form.classList.toggle('d-none', !result.isJoined && !result.canJoin);
            form.classList.toggle('d-inline', result.isJoined || result.canJoin);

            messageBox.textContent = '';

            const alert = document.createElement('div');

            alert.className = result.success
                ? 'alert alert-success'
                : 'alert alert-danger';

            alert.textContent = result.message;

            messageBox.appendChild(alert);
        }
        catch {
            messageBox.textContent = '';

            const alert = document.createElement('div');

            alert.className = 'alert alert-danger';
            alert.textContent =
                'Could not confirm the result. Please refresh the page.';

            messageBox.appendChild(alert);
        }
        finally {
            button.disabled = false;
        }
    });
});