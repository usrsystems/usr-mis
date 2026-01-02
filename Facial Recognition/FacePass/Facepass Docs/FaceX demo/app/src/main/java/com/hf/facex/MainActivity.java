package com.hf.facex;

import android.app.AlertDialog;
import android.content.DialogInterface;
import android.content.Intent;
import android.content.SharedPreferences;
import android.os.Build;
import android.os.Bundle;
import android.view.View;
import android.widget.CompoundButton;

import com.hf.facex.databinding.ActivityMainBinding;
import com.hf.facex.facepass.InitFacePassHandler;
import com.hf.facex.facepass.ScanFace2Activity;
import com.hf.facex.facepass.ScanFaceActivity;
import com.hf.facex.facepass.UserListActivity;

public class MainActivity extends BaseActivity {

    ActivityMainBinding mainBinding;

    EasyPermission easyPermission;

    CompoundButton.OnCheckedChangeListener listener = new CompoundButton.OnCheckedChangeListener() {
        @Override
        public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
            new AlertDialog.Builder(MainActivity.this)
                    .setTitle("CHANGE FACE MODE")
                    .setMessage("use "+ (isChecked?"DUALCAM":"RGB")+" mode APP need restart")
                    .setNegativeButton("cancel", new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            mainBinding.dualcam.setOnCheckedChangeListener(null);
                            mainBinding.dualcam.setChecked(!isChecked);
                            mainBinding.dualcam.setOnCheckedChangeListener(listener);
                        }
                    })
                    .setPositiveButton("ok", new DialogInterface.OnClickListener() {
                        @Override
                        public void onClick(DialogInterface dialog, int which) {
                            SharedPreferences sp = getSharedPreferences("FACEX",MODE_PRIVATE);
                            sp.edit().putBoolean("dualcam",isChecked).commit();
                            System.exit(0);
                        }
                    }).show();
        }
    };
    @Override
    public void onCreateBase(Bundle bundle) {
        mainBinding = ActivityMainBinding.inflate(getLayoutInflater());
        setContentView(mainBinding.getRoot());

        easyPermission = new EasyPermission(MainActivity.this);

        mainBinding.actionbar.titleStyle(getString(R.string.app_name));

        mainBinding.module.setText(Build.MODEL + "-" + Build.DISPLAY);
        mainBinding.vn.setText("version_name:" + getVersionName());
        mainBinding.vc.setText("version_code:" + getVersionCode() + "");

        SharedPreferences sp = getSharedPreferences("FACEX",MODE_PRIVATE);
        boolean dualcam = sp.getBoolean("dualcam",false);

        mainBinding.dualcam.setChecked(dualcam);

        mainBinding.dualcam.setOnCheckedChangeListener(listener);

        mainBinding.llScanface.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if (!easyPermission.manage_storage(MainActivity.this)) {
                    return;
                }
                easyPermission.storageAndCameraPhoneState(new EasyPermission.IPermissionResult() {
                    @Override
                    public void result(boolean allGranted) {
                        if (allGranted) {
                            if(dualcam){
                                startActivity(new Intent(MainActivity.this, ScanFace2Activity.class));
                            }else {
                                startActivity(new Intent(MainActivity.this, ScanFaceActivity.class));
                            }
                        }
                    }
                });
            }
        });
        mainBinding.llUser.setOnClickListener(new View.OnClickListener() {
            @Override
            public void onClick(View v) {
                if (!easyPermission.manage_storage(MainActivity.this)) {
                    return;
                }
                easyPermission.storageAndCameraPhoneState(new EasyPermission.IPermissionResult() {
                    @Override
                    public void result(boolean allGranted) {
                        if (allGranted) {
                            startActivity(new Intent(MainActivity.this, UserListActivity.class));
                        }
                    }
                });
            }
        });
    }
}
