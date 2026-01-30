import { UserManagerSettings } from "oidc-client-ts";

const authConfig: UserManagerSettings = {
  authority: "https://localhost:5001", // عنوان السيرفر اللي فيه IdentityServer
  client_id: "react-frontend-client",
  redirect_uri: "http://localhost:5173/callback", // لازم يطابق اللي بالـ Config.cs
  response_type: "code",
  scope: "openid profile foodapp.foodmenu.api.write roles",
  post_logout_redirect_uri: "http://localhost:5173/",
};

export default authConfig;
