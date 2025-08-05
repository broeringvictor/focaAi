"use client";
import { ReactNode } from "react";
import { cva, VariantProps } from "class-variance-authority";
import cn from "../../lib/utils/cn";

interface RequestAlertsProps extends VariantProps<typeof alertVariants> {
    children: ReactNode;
    className?: string;
    title?: string;
    onClose?: () => void;
    showIcon?: boolean;
    customIcon?: ReactNode;
}

export default function RequestAlerts({
    children,
    className,
    title,
    onClose,
    showIcon = true,
    customIcon,
    variant = "info",
    style = "default",
    direction = "horizontal",
    ...props
}: RequestAlertsProps) {
    
    const renderIcon = () => {
        if (customIcon) return customIcon;
        if (!showIcon) return null;

        switch (variant) {
            case "success":
                return (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 shrink-0 stroke-current" fill="none" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                );
            case "error":
                return (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 shrink-0 stroke-current" fill="none" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M10 14l2-2m0 0l2-2m-2 2l-2-2m2 2l2 2m7-2a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                );
            case "warning":
                return (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 shrink-0 stroke-current" fill="none" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-2.5L13.732 4c-.77-.833-1.732-.833-2.464 0L3.34 16.5c-.77.833.192 2.5 1.732 2.5z" />
                    </svg>
                );
            case "info":
            default:
                return (
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-6 w-6 shrink-0 stroke-current" fill="none" viewBox="0 0 24 24">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                );
        }
    };

    return (
        <div
            role="alert"
            className={cn(
                alertVariants({ variant, style, direction }),
                className
            )}
            {...props}
        >
            {renderIcon()}
            
            <div className="flex-1">
                {title && <div className="font-semibold">{title}</div>}
                <span>{children}</span>
            </div>

            {onClose && (
                <button
                    onClick={onClose}
                    className="btn btn-sm btn-circle btn-ghost ml-auto"
                    aria-label="Fechar alerta"
                >
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-4 w-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M6 18L18 6M6 6l12 12" />
                    </svg>
                </button>
            )}
        </div>
    );
}

const alertVariants = cva(
    "alert transition-all duration-200 ease-in-out",
    {
        variants: {
            variant: {
                info: "alert-info",
                success: "alert-success",
                warning: "alert-warning",
                error: "alert-error",
            },
            style: {
                default: "",
                outline: "alert-outline",
                dash: "alert-dash",
                soft: "alert-soft",
            },
            direction: {
                horizontal: "alert-horizontal",
                vertical: "alert-vertical",
            },
        },
        defaultVariants: {
            variant: "info",
            style: "default",
            direction: "horizontal",
        },
    }
);