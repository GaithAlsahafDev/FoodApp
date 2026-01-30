import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import LoadingSpinner from "../components/LoadingSpinner";

type PaymentResult = {
  status: string;
  isPaid: boolean;
  totalAmount: number;
  message: string;
  invoiceUrl?: string;
};

const PaymentResultPage = () => {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [paymentResult, setPaymentResult] = useState<PaymentResult | null>(null);
  const paymentIdRef = useRef<string | null>(null);
  const alreadyFetchedRef = useRef<boolean>(false);

  useEffect(() => {
    if (alreadyFetchedRef.current) return;
    alreadyFetchedRef.current = true;

    const id = localStorage.getItem("pendingPaymentId");
    paymentIdRef.current = id;

    if (!id) {
      setLoading(false);
      return;
    }

    const checkPayment = async () => {
      try {
        const response = await fetch(`/api/orders/payment/${id}`);
        if (!response.ok) throw new Error("Failed to check payment status");

        const data: PaymentResult = await response.json();
        setPaymentResult(data);

        if (data && data.isPaid) {
          localStorage.removeItem("pendingPaymentId");
        }
      } catch (error) {
        console.error("Error while checking payment:", error);
      } finally {
        setLoading(false);
      }
    };

    checkPayment();
  }, []);

  const handleBackHome = () => {
    localStorage.removeItem("pendingPaymentId");
    navigate("/");
  };

  const Wrapper = ({ children }: { children: React.ReactNode }) => (
    <div className="min-h-screen flex items-center justify-center bg-gray-100 px-4">
      <div className="bg-white rounded-xl shadow-lg p-8 w-full max-w-md text-center">{children}</div>
    </div>
  );

  if (loading) {
    return (
      <Wrapper>
        <LoadingSpinner />
        <p className="mt-4 text-lg font-medium text-gray-700">Checking payment status...</p>
      </Wrapper>
    );
  }

  if (!paymentIdRef.current || !paymentResult) {
    return (
      <Wrapper>
        <h2 className="text-2xl font-bold text-red-600 mb-2">Payment Failed</h2>
        <p className="text-gray-600 mb-6">We could not verify your payment.</p>
        <button
          onClick={handleBackHome}
          className="bg-blue-600 text-white font-semibold px-5 py-2 rounded hover:bg-blue-700"
        >
          Back to Home
        </button>
      </Wrapper>
    );
  }

  if (!paymentResult.isPaid) {
    return (
      <Wrapper>
        <h2 className="text-2xl font-bold text-red-600 mb-2">Payment Not Completed</h2>
        <p className="text-gray-600 mb-6">{paymentResult.message}</p>
        <button
          onClick={handleBackHome}
          className="bg-blue-600 text-white font-semibold px-5 py-2 rounded hover:bg-blue-700"
        >
          Back to Home
        </button>
      </Wrapper>
    );
  }

  return (
    <Wrapper>
      <h2 className="text-2xl font-bold text-green-600 mb-2">Payment Successful</h2>
      <p className="text-gray-700 mb-2">{paymentResult.message}</p>
      <p className="text-lg font-semibold text-gray-800 mb-6">
        Total Paid: €{paymentResult.totalAmount.toFixed(2)}
      </p>

      {paymentResult.invoiceUrl && (
        <p className="mb-6">
          <a
            href={paymentResult.invoiceUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="text-blue-600 underline font-medium"
          >
            View Invoice (PDF)
          </a>
        </p>
      )}

      <button
        onClick={handleBackHome}
        className="bg-blue-600 text-white font-semibold px-5 py-2 rounded hover:bg-blue-700"
      >
        Back to Home
      </button>
    </Wrapper>
  );
};

export default PaymentResultPage;
