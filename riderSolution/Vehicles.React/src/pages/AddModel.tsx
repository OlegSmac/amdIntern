import { Alert, Box, Button, Dialog, TextField } from "@mui/material";
import { useEffect, useState, type ChangeEvent } from "react";
import axios, { axiosPrivate } from "../api/axios";

type Request = {
  company: string;
  brand: string;
  model: string;
  year: number | "";
};

const AddModel = () => {
  const [form, setForm] = useState<Request>({
    company: "",
    brand: "",
    model: "",
    year: ""
  });

  const [successOpen, setSuccessOpen] = useState(false);

  useEffect(() => {
    const fetchCompanyName = async () => {
      try {
        const response = await axios.get(
          `/api/application-users/${localStorage.getItem("userId")}`
        );

        setForm(prev => ({
          ...prev,
          company: response.data.name
        }));
      } catch (err) {
        console.log(err);
      }
    };

    fetchCompanyName();
  }, []);

  // ⏱ auto close after 20 seconds
  useEffect(() => {
    if (!successOpen) return;

    const timer = setTimeout(() => {
      setSuccessOpen(false);
    }, 20000);

    return () => clearTimeout(timer);
  }, [successOpen]);

  const handleModelChange = (e: ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;

    setForm(prev => ({
      ...prev,
      [name]: name === "year" ? (value === "" ? "" : parseInt(value)) : value
    }));
  };

  const handleSubmit = async () => {
    try {
      await axiosPrivate.post(
        "api/notifications/sendAdminNotification",
        form
      );

      setSuccessOpen(true);
    } catch (err) {
      console.log(err);
    }
  };

  return (
    <>
      <Box
        sx={{
          mt: 12,
          flexGrow: 1,
          display: "flex",
          justifyContent: "center",
          padding: 4,
          gap: 2
        }}
      >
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
      </Box>

      {/* ✅ Centered success alert */}
      <Dialog
        open={successOpen}
        onClose={() => setSuccessOpen(false)}
      >
        <Alert
          severity="success"
          onClose={() => setSuccessOpen(false)}
          sx={{ minWidth: 360 }}
        >
          Request has been sent to admin for accepting.
        </Alert>
      </Dialog>
    </>
  );
};

export default AddModel;
