import { useFileUpload } from '../hooks/useFileUpload';

export default function FileUploader() {
  const { upload, status, progress, error } = useFileUpload();

  const handleChange = (e) => {
    const file = e.target.files?.[0];
    if (file) upload(file);
  };

  return (
    <div style={{ padding: 24 }}>
      <h2>Upload File</h2>
      <input type="file" onChange={handleChange} disabled={status === 'uploading'} />
      {status === 'uploading' && <p>Uploading… {progress}%</p>}
      {status === 'success' && <p>✅ Upload complete!</p>}
      {status === 'error' && <p style={{ color: 'red' }}>❌ {error}</p>}
    </div>
  );
}