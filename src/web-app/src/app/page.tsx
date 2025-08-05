import ActionDefaultBtn from "@/components/btns/action-default-btn";
import DefaultMenu from "@/components/nav-bar/default-menu";
import Image from "next/image";

export default function Home() {
  return (
    <>
      <DefaultMenu />
      <div className="font-sans grid grid-rows-[20px_1fr_20px] items-center justify-items-center min-h-screen p-8 pb-20 gap-16 sm:p-20">
        <main className="flex flex-col gap-[32px] row-start-2 items-center sm:items-start">
          <ActionDefaultBtn variant="primary">primary</ActionDefaultBtn>
          <ActionDefaultBtn variant="secondary">secondary</ActionDefaultBtn>
          <ActionDefaultBtn variant="accent">accent</ActionDefaultBtn>
          <ActionDefaultBtn variant="neutral">neutral</ActionDefaultBtn>
          <ActionDefaultBtn variant="ghost">ghost</ActionDefaultBtn>
          <ActionDefaultBtn variant="outline">outline</ActionDefaultBtn>
          <ActionDefaultBtn variant="success">success</ActionDefaultBtn>
          <ActionDefaultBtn variant="warning">warning</ActionDefaultBtn>
          <ActionDefaultBtn variant="error">error</ActionDefaultBtn>
        </main>
      </div>
    </>
  );
}
