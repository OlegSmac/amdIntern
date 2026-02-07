import { Alert, Box, Button, Snackbar, TextField } from "@mui/material";
import { useEffect, useState, type ChangeEvent } from "react";
import axios, { axiosPrivate } from "../api/axios";

type Request = {
    company: string;
    brand: string;
    model: string;
    year: number | "";
}

const AddModel = () => {
    const [form, setForm] = useState<Request>({
        company: "",
        brand: "",
        model: "",
        year: ""
    });
    const [successSnackbarOpen, setSuccessSnackbarOpen] = useState(false);

    useEffect(() => {
        const fetchCompanyName = async () => {
            try {
                const response = await axios.get(`/api/application-users/${localStorage.getItem('userId')}`);
                form.company = response.data.name;
            } catch (err) {
                console.log(err);
            }
        }

        fetchCompanyName();
    }, [])

    const handleModelChange = (e: ChangeEvent<HTMLInputElement>) => {
        const { name, value } = e.target;
        setForm((prev) => ({
            ...prev,
            [name]: name === "year" ? (value === "" ? "" : parseInt(value)) : value
        }))
    }

    const handleSubmit = async () => {
        try {
            await axiosPrivate.post("api/notifications/sendAdminNotification", form);
            setSuccessSnackbarOpen(true);
        } catch (err) {
            console.log(err);
        }
    }
    
    return (
        <Box sx={{ 
            mt: 12,
            flexGrow: 1,
            display: 'flex',
            justifyContent: 'center',
            padding: 4,
            gap: 2 }}>

            <TextField
                label="Brand"
                name="brand"
                value={form.brand}
                onChange={handleModelChange}
            />

            <TextField
                label="Model"
                name="model"
                value={form.model}
                onChange={handleModelChange}
            />

            <TextField
                label="Year"
                name="year"
                type="number"
                value={form.year}
                onChange={handleModelChange}
            />

            <Button 
                variant="contained" 
                onClick={handleSubmit}
                sx={{ width: 150, height: 54, ml: 2 }}
            >
                Send Request
            </Button>

            <Snackbar
                open={successSnackbarOpen}
                autoHideDuration={6000}
                onClose={() => setSuccessSnackbarOpen(false)}
                anchorOrigin={{ vertical: 'top', horizontal: 'left' }}
                sx={{
                    position: 'fixed',
                    top: '50%',
                    left: '50%',
                    transform: 'translate(-50%, -50%)'
                }}
                >
                <Alert
                    onClose={() => setSuccessSnackbarOpen(false)}
                    severity="success"
                    sx={{ minWidth: 320 }}
                >
                    Request has been sent to admin for accepting.
                </Alert>
            </Snackbar>

        </Box>
    );
}

export default AddModel;