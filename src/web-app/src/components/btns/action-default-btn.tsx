"use client";
import {ButtonHTMLAttributes, ReactNode, MouseEvent} from "react";
import {cva, VariantProps} from "class-variance-authority";
import cn from "../../lib/utils/cn";

interface ActionDefaultBtnProps extends ButtonHTMLAttributes<HTMLButtonElement>, VariantProps<typeof buttonVariants> {
    onClick?: (e: MouseEvent<HTMLButtonElement>) => void;
    children: ReactNode;
    loading?: boolean;
    loadingText?: string;

}

export default function ActionDefaultBtn({
    children,
    className,
    loading = false,
    loadingText = "Carregando…",
    variant = "primary",
    size = "md",
    ...props
}: ActionDefaultBtnProps) {
    return (
        <button
            {...props}
            className={cn(
                buttonVariants({ variant, size }),
                loading && "cursor-not-allowed",
                className
            )}
            onClick={(e) => {
                e.stopPropagation();
                if (!loading && props.onClick) props.onClick(e);
            }}
            disabled={loading || props.disabled}
        >
            {loading ? (
                <>
                    <svg
                        className="mr-3 size-5 animate-spin"
                        viewBox="0 0 24 24"
                        fill="none"
                        xmlns="http://www.w3.org/2000/svg"
                    >
                        <circle
                            className="opacity-30"
                            cx="12"
                            cy="12"
                            r="10"
                            stroke="currentColor"
                            strokeWidth="4"
                        />
                        <path
                            className="opacity-100"
                            fill="currentColor"
                            d="M4 12a8 8 0 018-8v4a4 4 0 00-4 4H4z"
                        />
                    </svg>
                    <span className="font-semibold">{loadingText}</span>
                </>
            ) : (
                children
            )}
        </button>
    );
}

const buttonVariants = cva(
    "btn font-medium transition-all duration-200 ease-in-out focus:outline-none focus:ring-2 focus:ring-offset-2",
    {
        variants: {
            variant: {
                primary: "btn-primary shadow-md hover:shadow-lg active:scale-95",
                secondary: "btn-secondary shadow-sm hover:shadow-md active:scale-95",
                accent: "btn-accent shadow-md hover:shadow-lg active:scale-95",
                neutral: "btn-neutral shadow-sm hover:shadow-md active:scale-95",
                ghost: "btn-ghost hover:bg-base-200 active:scale-95",
                outline: "btn-outline border-2 hover:bg-primary hover:text-primary-content active:scale-95",
                success: "btn-success shadow-md hover:shadow-lg active:scale-95",
                warning: "btn-warning shadow-md hover:shadow-lg active:scale-95",
                error: "btn-error shadow-md hover:shadow-lg active:scale-95",
            },
            size: {
                xs: "btn-xs text-xs",
                sm: "btn-sm text-sm",
                md: "btn-md text-base",
                lg: "btn-lg text-lg",
                xl: "btn-xl text-xl",
            },
        },
        defaultVariants: {
            variant: "primary",
            size: "md",
        },
    }
);
