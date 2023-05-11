import { TransactionPostModel } from "./TransactionPost-model";

export class DonationPostModel {
  transaction: TransactionPostModel = new TransactionPostModel;
  projectinfo!: string;
  Address!: string;
  SocialNumber!: string;
  Country!: string;
  DataofBirth!: string;
  IdFiscalNiDi!: string;
  Email!: string;
  Entity !: string;
  FirstName!: string;
  IdFiscal !: string;
  LastName !: string;
  Locality !: string;
  Phone  !: string;
}
