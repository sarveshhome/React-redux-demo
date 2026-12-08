import { useState } from 'react';
import { uploadFile } from '../api/uploadApi';

export function useFileUpload() {
  const [status, setStatus] = useState('idle');
  const [progress, setProgress] = useState(0);
  const [error, setError] = useState(null);

  const upload = async (file) => {
    setStatus('uploading');
    setProgress(0);
    setError(null);

    try {
      const result = await uploadFile(file, (p) => setProgress(p));
      setStatus('success');
      return result;
    } catch (err) {
      setStatus('error');
      setError(err.message);
      throw err;
    }
  };

  return { upload, status, progress, error };
}
